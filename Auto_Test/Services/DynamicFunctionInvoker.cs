using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.Services;
namespace Auto_Test
{
    public class DynamicFunctionInvoker
    {
        private readonly Dictionary<string, MethodInfo> _methodDictionary = new Dictionary<string, MethodInfo>();
        private readonly Dictionary<JobType, MethodInfo> _jobTypeMap = new Dictionary<JobType, MethodInfo>();
        private readonly object _targetInstance;
        public event EventHandler<string> jd報告進度;
        public DynamicFunctionInvoker(object targetInstance)
        {
            _targetInstance = targetInstance ?? throw new ArgumentNullException(nameof(targetInstance));
            var targetType = targetInstance.GetType();
            var eventInfo2 = targetType.GetEvent("zx執行進度Evenhandle");
            if (eventInfo2 != null)
            {
                EventHandler<string> handler2 = EVhandler2;
                eventInfo2.AddEventHandler(targetInstance, handler2);
            }
            InitializeMethodDictionary();
        }
        private void EVhandler2(object sender, string sn)
        {
            jd報告進度?.Invoke(sender, sn);
        }
        private void InitializeMethodDictionary()
        {
            _methodDictionary.Clear();
            _jobTypeMap.Clear();
            var methods = _targetInstance.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance);
            foreach (var method in methods)
            {
                if (method.IsSpecialName) continue;
                // 方法名映射（fallback）
                _methodDictionary[method.Name] = method;
                // JobHandlerAttribute 映射（優先）
                var attr = method.GetCustomAttribute<JobHandlerAttribute>();
                if (attr != null)
                {
                    _jobTypeMap[attr.JobType] = method;
                }
            }
        }
        public void ReloadMethodDictionary()
        {
            InitializeMethodDictionary();
        }
        #region 按 JobType 調用（推薦）
        public Task<object> InvokeAsync(JobType jobType, params object[] parameters)
        {
            return InvokeByJobType(jobType, parameters, null);
        }
        public Task<object> InvokeAsync(JobType jobType, CancellationToken cancellationToken, params object[] parameters)
        {
            return InvokeByJobType(jobType, parameters, cancellationToken);
        }
        private async Task<object> InvokeByJobType(
            JobType jobType, object[] parameters, CancellationToken? cancellationToken)
        {
            if (!_jobTypeMap.TryGetValue(jobType, out MethodInfo method))
            {
                // fallback 到方法名查找
                string fallbackKey = jobType.ToString();
                if (!_methodDictionary.TryGetValue(fallbackKey, out method))
                {
                    throw new KeyNotFoundException(
                        $"未找到 JobType={jobType} 的處理方法，請確認是否標記了 [JobHandler] 特性");
                }
            }
            return await InvokeMethodAsync(method, parameters, cancellationToken);
        }
        #endregion
        #region 按方法名調用（向後兼容）
        public object Invoke(string methodKey)
        {
            return Invoke(methodKey, null);
        }
        public object Invoke(string methodKey, params object[] parameters)
        {
            return InvokeInternal(methodKey, false, parameters).GetAwaiter().GetResult();
        }
        public Task<object> InvokeAsync(string methodKey)
        {
            return InvokeAsync(methodKey, null);
        }
        public Task<object> InvokeAsync(string methodKey, params object[] parameters)
        {
            return InvokeInternal(methodKey, true, parameters);
        }
        public Task<object> InvokeAsync(string methodKey, CancellationToken cancellationToken, params object[] parameters)
        {
            return InvokeInternal(methodKey, true, parameters, cancellationToken);
        }
        private async Task<object> InvokeInternal(
            string methodKey,
            bool async,
            object[] parameters,
            CancellationToken? cancellationToken = null)
        {
            if (!_methodDictionary.TryGetValue(methodKey, out MethodInfo method))
            {
                throw new KeyNotFoundException($"Method with key '{methodKey}' not found");
            }
            return await InvokeMethodAsync(method, parameters, cancellationToken);
        }
        #endregion
        #region 核心調用邏輯
        private async Task<object> InvokeMethodAsync(
            MethodInfo method, object[] parameters, CancellationToken? cancellationToken)
        {
            try
            {
                ValidateParameters(method, parameters);
                cancellationToken?.ThrowIfCancellationRequested();
                if (IsAsyncMethod(method))
                {
                    var task = (Task)method.Invoke(_targetInstance, parameters);
                    if (cancellationToken.HasValue)
                    {
                        var completedTask = await Task.WhenAny(
                            task,
                            Task.Delay(Timeout.Infinite, cancellationToken.Value)
                        ).ConfigureAwait(false);

                        // 先檢查取消：若取消請求先抵達則直接拋出，不繼續 await 原 task
                        cancellationToken?.ThrowIfCancellationRequested();

                        // 原 task 先完成 → 必須 await 以觀察潛在異常（避免 UnobservedTaskException）
                        await task.ConfigureAwait(false);
                    }
                    else
                    {
                        await task.ConfigureAwait(false);
                    }
                    return GetTaskResult(task);
                }
                else
                {
                    cancellationToken?.ThrowIfCancellationRequested();
                    return method.Invoke(_targetInstance, parameters);
                }
            }
            catch (TargetInvocationException ex)
            {
                throw ex.InnerException ?? ex;
            }
            catch (OperationCanceledException)
            {
                Debug.WriteLine($"方法调用已取消: {method.Name}");
                throw;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"调用错误: {method.Name} - {ex.Message}");
                throw;
            }
        }
        private void ValidateParameters(MethodInfo method, object[] parameters)
        {
            ParameterInfo[] paramInfos = method.GetParameters();
            int providedParamCount = parameters?.Length ?? 0;
            int expectedParamCount = paramInfos.Length;
            if (expectedParamCount != providedParamCount)
            {
                throw new ArgumentException(
                    $"参数数量错误: 需要 {expectedParamCount} 个参数，但提供了 {providedParamCount} 个");
            }
            for (int i = 0; i < expectedParamCount; i++)
            {
                if (parameters?[i] == null) continue;
                if (!paramInfos[i].ParameterType.IsInstanceOfType(parameters[i]))
                {
                    throw new ArgumentException(
                        $"参数 {i} 类型错误: 需要 {paramInfos[i].ParameterType.Name}，提供的是 {parameters[i].GetType().Name}");
                }
            }
        }
        private bool IsAsyncMethod(MethodInfo method)
        {
            return method.ReturnType == typeof(Task) ||
                   (method.ReturnType.IsGenericType && method.ReturnType.GetGenericTypeDefinition() == typeof(Task<>));
        }
        private object GetTaskResult(Task task)
        {
            if (!task.GetType().IsGenericType)
                return null;
            var resultProperty = task.GetType().GetProperty("Result");
            return resultProperty?.GetValue(task);
        }
        #endregion
    }
}
