namespace BookingManagementServiceProject.Exception
{
    public class ApiException : System.Exception
    {
        public int StatusCode { get; }

        public ApiException(int statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
