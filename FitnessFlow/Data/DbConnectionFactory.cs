using Microsoft.Data.Sqlite;

namespace FitnessFlow.Data
{
    public static class AppConfig
    {
        public const string ConnectionString = "Data Source=fitnessflow.db";
    }

    public static class DbConnectionFactory
    {
        public static SqliteConnection Create()
        {
            return new SqliteConnection(AppConfig.ConnectionString);
        }
    }
}