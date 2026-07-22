using System;

namespace Auto_Test.Services
{
    [AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
    public sealed class JobHandlerAttribute : Attribute
    {
        public JobType JobType { get; }

        public JobHandlerAttribute(JobType jobType)
        {
            JobType = jobType;
        }
    }
}