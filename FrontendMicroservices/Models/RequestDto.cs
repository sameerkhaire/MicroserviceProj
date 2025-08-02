using static FrontendMicroservices.Utility.SD;

namespace FrontendMicroservices.Models
{
    public class RequestDto
    {
        public APIType APIType { get; set; } = APIType.GET;
        public string Url { get; set; }
        public object Data { get; set; }
        public string AccessToken { get; set; }
    }
}
