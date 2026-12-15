namespace MS.AccountManager.Crosscuting.Dtos
{
    public class Error
    {
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public Error(string code, string description)
        {
            Code = code;
            Description = description;
        }

        public static Error Build(string code, string description)
        {
            return new Error(code, description);
        }
    }
}
