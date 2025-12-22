namespace Agency.ASP.Models
{
    public class ApiResponse<T>
    {
        public string Status { get; set; }
        public int Code { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }
    public class ApiResponse
    {
        public string Status { get; set; }
        public int Code { get; set; }
        public string Message { get; set; }
        public Object Data { get; set; }
    }
}
