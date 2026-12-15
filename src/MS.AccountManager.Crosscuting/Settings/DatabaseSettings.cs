namespace MS.AccountManager.Crosscuting.Settings
{
    public class DatabaseSettings
    {
        public const string SectionName = "Database";
        public string ConnectionString { get; set; } = string.Empty;
        public int WarmUpConnections { get; set; } = 10;
    }
}
