using DbUp;

namespace Infrastructure;

public static class DatabaseMigrator
{
    // 資料庫不存在時先建立，再依檔名順序執行還沒跑過的 Migrations/*.sql。
    // 跑過的檔案記錄在資料庫的 SchemaVersions 資料表。
    public static void Migrate(string connectionString)
    {
        EnsureDatabase.For.SqlDatabase(connectionString);

        var result = DeployChanges.To
            .SqlDatabase(connectionString)
            .WithScriptsEmbeddedInAssembly(
                typeof(DatabaseMigrator).Assembly,
                name => name.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
            .WithTransactionPerScript()
            .LogToConsole()
            .Build()
            .PerformUpgrade();

        if (!result.Successful)
        {
            var scriptName = result.ErrorScript?.Name ?? "（未執行到任何檔案）";
            throw new InvalidOperationException($"資料庫更新失敗，檔案：{scriptName}", result.Error);
        }
    }
}
