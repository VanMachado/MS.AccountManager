namespace MS.AccountManager.Crosscuting.Constatnts
{
    public class ClientQueries
    {
        public const string Create = @"
            INSERT INTO Clients (ClientName, Document, Status)
                OUTPUT INSERTED.Id
            VALUES (@ClientName, @Document, @Status);";

        public const string Update = @"
            UPDATE Clients
               SET ClientName = @ClientName,
                   Document   = @Document,
                   Status     = @Status
            OUTPUT INSERTED.Id,
                   INSERTED.ClientName,
                   INSERTED.Document,
                   INSERTED.Status
             WHERE Id = @Id;";

        public const string GetAll = @"
            SELECT COUNT_BIG(1)
            FROM Clients;

            SELECT Id, ClientName, Document, Status
            FROM Clients
            ORDER BY Id
            OFFSET @Offset ROWS
            FETCH NEXT @PageSize ROWS ONLY;";

        public const string GetById = @"
            SELECT Id, ClientName, Document, Status
              FROM Clients
             WHERE Id = @Id;";

        public const string DeleteById = @"
            DELETE FROM Clients
             WHERE Id = @Id;";
    }
}
