using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.Models;
namespace Auto_Test.Services
{
    /// <summary>
    /// 测试记录管理器
    /// </summary>
    public class TestRecordManager
    {
        private const string ResultPass = "Pass";
        private const string ResultBreak = "Break";
        private const string ResultFailed = "Failed";
        private const string BreakKeyword = "Break";
        private const string CancelKeyword = "取消";
        private readonly string _connectionString;
        private TestRecord _currentRecord;
        private DateTime _startTime;
        private int _failedStepIndex = -1;
        private string _failedStepName = "";
        private bool _recordSaved = false;
        public TestRecordManager()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string dbDirectory = Path.Combine(appDataPath, "AutoTest");
            string dbPath = Path.Combine(dbDirectory, "TestRecords.db");
            if (!Directory.Exists(dbDirectory))
            {
                Directory.CreateDirectory(dbDirectory);
            }
            _connectionString = $"Data Source={dbPath};Version=3;";
            InitializeDatabase();
        }
        private void InitializeDatabase()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string createTableSql = @"
                    CREATE TABLE IF NOT EXISTS TestRecords (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        RecordId TEXT NOT NULL UNIQUE,
                        FinalResult TEXT NOT NULL,
                        StartTime DATETIME NOT NULL,
                        EndTime DATETIME,
                        TotalDuration INTEGER,
                        TotalSteps INTEGER,
                        FailedStepNumber INTEGER,
                        FailedStepName TEXT,
                        SN TEXT,
                        Operator TEXT,
                        Station TEXT,
                        TestMode TEXT,
                        ErrorMessage TEXT
                    );
                ";
                using (var command = new SQLiteCommand(createTableSql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
        public void StartNewTest(System.Collections.Immutable.ImmutableList<SaveFile> testSteps, TestOrchestrationOptions options, string stationName = null)
        {
            _currentRecord = new TestRecord
            {
                RecordId = GenerateRecordId(),
                StartTime = DateTime.Now,
                SN = options.SerialNumber,
                Operator = Environment.UserName,
                Station = stationName ?? GetStationName(),
                TestMode = options.IsManualMode ? "Manual" : "Auto",
                TotalSteps = testSteps.Count
            };
            _startTime = DateTime.Now;
            _failedStepIndex = -1;
            _failedStepName = "";
            _recordSaved = false;
        }
        public void RecordStepFailure(int stepIndex, SaveFile step, string errorMessage)
        {
            if (_failedStepIndex == -1)
            {
                _failedStepIndex = stepIndex;
                _failedStepName = step.bt標題;
                _currentRecord.ErrorMessage = errorMessage;
            }
        }
        public async Task CompleteTest(TestSuiteResult suiteResult)
        {
            if (_currentRecord == null || _recordSaved) return;
            _currentRecord.EndTime = DateTime.Now;
            _currentRecord.TotalDuration = (int)(_currentRecord.EndTime.Value - _currentRecord.StartTime).TotalSeconds;
            if (_failedStepIndex != -1)
            {
                _currentRecord.FailedStepNumber = _failedStepIndex;
                _currentRecord.FailedStepName = _failedStepName;
            }
            if (suiteResult.IsSuccess)
            {
                _currentRecord.FinalResult = ResultPass;
            }
            else if (!string.IsNullOrEmpty(suiteResult.Message) && 
                     (suiteResult.Message.Contains(BreakKeyword) || suiteResult.Message.Contains(CancelKeyword)))
            {
                _currentRecord.FinalResult = ResultBreak;
            }
            else
            {
                _currentRecord.FinalResult = ResultFailed;
            }
            await SaveToDatabaseAsync(_currentRecord);
            _recordSaved = true;
        }
        private Task SaveToDatabaseAsync(TestRecord record)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var connection = new SQLiteConnection(_connectionString))
                    {
                        connection.Open();
                        string insertSql = @"
                            INSERT INTO TestRecords (
                                RecordId, FinalResult, StartTime, EndTime, TotalDuration,
                                TotalSteps, FailedStepNumber, FailedStepName, SN, Operator,
                                Station, TestMode, ErrorMessage
                            ) VALUES (
                                @RecordId, @FinalResult, @StartTime, @EndTime, @TotalDuration,
                                @TotalSteps, @FailedStepNumber, @FailedStepName, @SN, @Operator,
                                @Station, @TestMode, @ErrorMessage
                            )
                        ";
                        using (var command = new SQLiteCommand(insertSql, connection))
                        {
                            command.Parameters.AddWithValue("@RecordId", record.RecordId);
                            command.Parameters.AddWithValue("@FinalResult", record.FinalResult);
                            command.Parameters.AddWithValue("@StartTime", record.StartTime);
                            command.Parameters.AddWithValue("@EndTime", record.EndTime.HasValue ? (object)record.EndTime.Value : DBNull.Value);
                            command.Parameters.AddWithValue("@TotalDuration", record.TotalDuration);
                            command.Parameters.AddWithValue("@TotalSteps", record.TotalSteps);
                            command.Parameters.AddWithValue("@FailedStepNumber", record.FailedStepNumber.HasValue ? (object)record.FailedStepNumber.Value : DBNull.Value);
                            command.Parameters.AddWithValue("@FailedStepName", record.FailedStepName ?? "");
                            command.Parameters.AddWithValue("@SN", record.SN ?? "");
                            command.Parameters.AddWithValue("@Operator", record.Operator ?? "");
                            command.Parameters.AddWithValue("@Station", record.Station ?? "");
                            command.Parameters.AddWithValue("@TestMode", record.TestMode ?? "");
                            command.Parameters.AddWithValue("@ErrorMessage", record.ErrorMessage ?? "");
                            command.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"保存测试记录失败: {ex.Message}");
                }
            });
        }
        private string GenerateRecordId()
        {
            return $"{DateTime.Now:yyyyMMddHHmmssfff}_{Guid.NewGuid().ToString("N").Substring(0, 8)}";
        }
        private string GetStationName()
        {
            return Environment.MachineName;
        }
        public Task<DataTable> GetDailyStatsAsync(DateTime startDate, DateTime endDate, string station = null)
        {
            return Task.Run(() =>
            {
                var result = new DataTable();
                try
                {
                    using (var connection = new SQLiteConnection(_connectionString))
                    {
                        connection.Open();
                        string sql = $@"
                            SELECT
                                DATE(StartTime) as TestDate,
                                COUNT(*) as TotalTests,
                                SUM(CASE WHEN FinalResult = '{ResultPass}' THEN 1 ELSE 0 END) as PassCount,
                                SUM(CASE WHEN FinalResult = '{ResultFailed}' THEN 1 ELSE 0 END) as FailedCount,
                                SUM(CASE WHEN FinalResult = '{ResultBreak}' THEN 1 ELSE 0 END) as BreakCount,
                                ROUND(AVG(TotalDuration), 2) as AvgDuration,
                                ROUND(SUM(CASE WHEN FinalResult = '{ResultPass}' THEN 1 ELSE 0 END) * 100.0 / COUNT(*), 2) as PassRate
                            FROM TestRecords
                            WHERE DATE(StartTime) BETWEEN @StartDate AND @EndDate
                        ";
                        if (!string.IsNullOrEmpty(station) && station != "全部機種")
                        {
                            sql += " AND Station = @Station";
                        }
                        sql += " GROUP BY DATE(StartTime) ORDER BY TestDate DESC";
                        using (var command = new SQLiteCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@StartDate", startDate.ToString("yyyy-MM-dd"));
                            command.Parameters.AddWithValue("@EndDate", endDate.ToString("yyyy-MM-dd"));
                            if (!string.IsNullOrEmpty(station) && station != "全部機種")
                            {
                                command.Parameters.AddWithValue("@Station", station);
                            }
                            using (var adapter = new SQLiteDataAdapter(command))
                            {
                                adapter.Fill(result);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"获取日统计失败: {ex.Message}");
                }
                return result;
            });
        }
        public Task<DataTable> GetHourlyStatsAsync(DateTime date, string station = null)
        {
            return Task.Run(() =>
            {
                var result = new DataTable();
                try
                {
                    using (var connection = new SQLiteConnection(_connectionString))
                    {
                        connection.Open();
                        string sql = $@"
                            SELECT
                                strftime('%H', StartTime) as TestHour,
                                COUNT(*) as TotalTests,
                                SUM(CASE WHEN FinalResult = '{ResultPass}' THEN 1 ELSE 0 END) as PassCount,
                                SUM(CASE WHEN FinalResult = '{ResultFailed}' THEN 1 ELSE 0 END) as FailedCount,
                                SUM(CASE WHEN FinalResult = '{ResultBreak}' THEN 1 ELSE 0 END) as BreakCount
                            FROM TestRecords
                            WHERE DATE(StartTime) = @TestDate
                        ";
                        if (!string.IsNullOrEmpty(station) && station != "全部機種")
                        {
                            sql += " AND Station = @Station";
                        }
                        sql += " GROUP BY strftime('%H', StartTime) ORDER BY TestHour";
                        using (var command = new SQLiteCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@TestDate", date.ToString("yyyy-MM-dd"));
                            if (!string.IsNullOrEmpty(station) && station != "全部機種")
                            {
                                command.Parameters.AddWithValue("@Station", station);
                            }
                            using (var adapter = new SQLiteDataAdapter(command))
                            {
                                adapter.Fill(result);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"获取小时统计失败: {ex.Message}");
                }
                return result;
            });
        }
        public Task<DataTable> GetFailedStepStatsAsync(DateTime startDate, DateTime endDate, string station = null)
        {
            return Task.Run(() =>
            {
                var result = new DataTable();
                try
                {
                    using (var connection = new SQLiteConnection(_connectionString))
                    {
                        connection.Open();
                        string sql = $@"
                            SELECT
                                FailedStepName as StepName,
                                COUNT(*) as FailureCount,
                                ROUND(COUNT(*) * 100.0 / (SELECT COUNT(*) FROM TestRecords
                                    WHERE DATE(StartTime) BETWEEN @StartDate AND @EndDate
                                    AND FinalResult = '{ResultFailed}'
                        ";
                        if (!string.IsNullOrEmpty(station) && station != "全部機種")
                        {
                            sql += " AND Station = @Station";
                        }
                        sql += $@"), 2) as FailureRate
                            FROM TestRecords
                            WHERE DATE(StartTime) BETWEEN @StartDate AND @EndDate
                                AND FinalResult = '{ResultFailed}'
                                AND FailedStepName IS NOT NULL
                                AND FailedStepName != ''
                        ";
                        if (!string.IsNullOrEmpty(station) && station != "全部機種")
                        {
                            sql += " AND Station = @Station";
                        }
                        sql += " GROUP BY FailedStepName ORDER BY FailureCount DESC LIMIT 20";
                        using (var command = new SQLiteCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@StartDate", startDate.ToString("yyyy-MM-dd"));
                            command.Parameters.AddWithValue("@EndDate", endDate.ToString("yyyy-MM-dd"));
                            if (!string.IsNullOrEmpty(station) && station != "全部機種")
                            {
                                command.Parameters.AddWithValue("@Station", station);
                            }
                            using (var adapter = new SQLiteDataAdapter(command))
                            {
                                adapter.Fill(result);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"获取失败步骤统计失败: {ex.Message}");
                }
                return result;
            });
        }
        public Task<List<string>> GetAllStationsAsync(DateTime startDate, DateTime endDate)
        {
            return Task.Run(() =>
            {
                var stations = new List<string>();
                try
                {
                    using (var connection = new SQLiteConnection(_connectionString))
                    {
                        connection.Open();
                        string sql = @"
                            SELECT DISTINCT Station
                            FROM TestRecords
                            WHERE DATE(StartTime) BETWEEN @StartDate AND @EndDate
                            ORDER BY Station
                        ";
                        using (var command = new SQLiteCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@StartDate", startDate.ToString("yyyy-MM-dd"));
                            command.Parameters.AddWithValue("@EndDate", endDate.ToString("yyyy-MM-dd"));
                            using (var reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    var station = reader["Station"].ToString();
                                    if (!string.IsNullOrEmpty(station))
                                    {
                                        stations.Add(station);
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"获取站别列表失败: {ex.Message}");
                }
                return stations;
            });
        }
    }
}