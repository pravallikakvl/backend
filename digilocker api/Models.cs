namespace DigiLockerAPI.Models
{
    public class User
    {
        public string UserType { get; set; }  // "Student" or "Institute"
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
