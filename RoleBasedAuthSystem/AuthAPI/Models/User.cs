namespace AuthAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public string Role { get; set; } // Admin, Staff, User

        public bool IsApproved { get; set; } = false;
    }
}