namespace Genasys.OrderProcessing.Contracts.Requests
{
    public class AuthRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
