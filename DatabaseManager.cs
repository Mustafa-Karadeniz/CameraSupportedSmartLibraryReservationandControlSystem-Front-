using System.Data;
using System.Data.SQLite;

namespace Yolo_VS_Proje
{
    public static class DatabaseManager
    {
        private static string _connectionString = @"Data Source=C:\Proje\Proje.db;Version=3;";

        // Video_source tablosuna asenkron kayıt ekler
        public static async Task<long> AddVideoSourceAsync(string path, string cameraName)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                await conn.OpenAsync();
                string sql = "INSERT INTO Video_source (camera_name, path) VALUES (@cam, @path); SELECT last_insert_rowid();";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cam", (object)cameraName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@path", path);
                    var result = await cmd.ExecuteScalarAsync();
                    return (long)result;
                }
            }
        }

        // Tables ve Table_status kayıtlarını asenkron ve transaction kullanarak oluşturur
        public static async Task CreateTablesAndStatusAsync(long videoId, int tableCount, List<string> statuses)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        for (int i = 1; i <= tableCount; i++)
                        {
                            // Tables tablosuna ekle
                            string sqlTable = "INSERT INTO Tables (video_id) VALUES (@vid); SELECT last_insert_rowid();";
                            long tableId;
                            using (var cmd = new SQLiteCommand(sqlTable, conn))
                            {
                                cmd.Parameters.AddWithValue("@vid", videoId);
                                var tableResult = await cmd.ExecuteScalarAsync();
                                tableId = (long)tableResult;
                            }

                            // Table_status tablosuna ekle
                            string status = statuses[i - 1];
                            int reserved = (status == "Rezerve") ? 1 : 0;
                            string sqlStatus = "INSERT INTO Table_status (table_id, IA, reserved, update_time) VALUES (@tid, 0, @res, @time);";
                            using (var cmd = new SQLiteCommand(sqlStatus, conn))
                            {
                                cmd.Parameters.AddWithValue("@tid", tableId);
                                cmd.Parameters.AddWithValue("@res", reserved);
                                cmd.Parameters.AddWithValue("@time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Koordinatları asenkron günceller
        public static async Task UpdateTableCoordinatesAsync(long videoId, int tableIndex, string coordinates)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                await conn.OpenAsync();
                string sql = @"UPDATE Tables SET coordinate = @coord 
                               WHERE table_id = (SELECT table_id FROM Tables WHERE video_id = @vid LIMIT 1 OFFSET @offset)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@coord", coordinates);
                    cmd.Parameters.AddWithValue("@vid", videoId);
                    cmd.Parameters.AddWithValue("@offset", tableIndex - 1);
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        // Dashboard için videoları asenkron çeker
        public static async Task<DataTable> GetAllVideosAsync()
        {
            DataTable dt = new DataTable();
            using (var conn = new SQLiteConnection(_connectionString))
            {
                await conn.OpenAsync();
                string sql = "SELECT video_id, camera_name, path FROM Video_source";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    dt.Load(reader);
                }
            }
            return dt;
        }
    }
}