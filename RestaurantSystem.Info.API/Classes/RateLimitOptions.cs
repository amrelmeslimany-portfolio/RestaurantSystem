namespace RestaurantSystem.Info.API.Classes
{
    public class RateLimitOptions
    {
        public bool EnableEndpointRateLimiting { get; set; }
        public bool StackBlockedRequests { get; set; }
        public string RealIpHeader { get; set; }
        public string ClientIdHeader { get; set; }
        public int HttpStatusCode { get; set; } = 429;
        public string QuotaExceededResponse { get; set; }
        public List<RateLimitRule> GeneralRules { get; set; } = new();
    }

    public class IpRateLimitPolicies
    {
        public List<IpRateLimitPolicy> IpRules { get; set; } = new();
    }

    public class IpRateLimitPolicy
    {
        public string Ip { get; set; }
        public List<RateLimitRule> Rules { get; set; } = new();
    }

    public class RateLimitRule
    {
        public string Endpoint { get; set; } // e.g., "*", "/api/orders", etc.
        public string Period { get; set; }   // e.g., "1s", "1m", "1h"
        public long Limit { get; set; }
    }
}