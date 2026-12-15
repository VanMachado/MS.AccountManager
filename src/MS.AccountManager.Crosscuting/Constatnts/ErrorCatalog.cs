using MS.AccountManager.Crosscuting.Dtos;

namespace MS.AccountManager.Crosscuting.Constatnts
{
    public static class ErrorCatalog
    {       
        public static Error ClientNotFound => 
            Error.Build(code: "ONB-ERR-001", description: "Cliente nao encontrado");

        public static Error InvalidParameters =>
            Error.Build(code: "ONB-ERR-002", description: "Parametros invalidos");
    }
}
