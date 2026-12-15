using MS.AccountManager.Crosscuting.Dtos;

namespace MS.AccountManager.Crosscuting.Results
{
    public class Response<TValue>
    {
        public bool IsSuccess => Error is null;
        public TValue? Value { get; }
        public Error? Error { get; }
        
        private Response(TValue? value, Error? error)
        {
            Value = value;
            Error = error;
        }        

        public static Response<TValue> Success(TValue value)
            => new(value, null);

        public static Response<TValue> Failure(Error error)
        {
            ArgumentNullException.ThrowIfNull(error);
            return new(default, error);
        }
    }
}
