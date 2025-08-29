namespace MantuAPi.Model
{
    public class User
    {
        public int id { get; set; }
        public string name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string gender { get; set; }
        public string Address { get; set; }
        public decimal Salary { get; set; }
        public string? PhotoUrl { get; set; }   // NEW
        public string Launguage { get; set; }
        public string Department { get; set; }
    }
}
