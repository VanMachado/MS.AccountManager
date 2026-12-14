using MS.AccountManager.Domain.Enums;

namespace MS.AccountManager.Domain.Entities
{
    public class Client
    {
        public int Id { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string Document { get; set; } = string.Empty;
        public AccountStatus Status { get; set; }
    }
}
