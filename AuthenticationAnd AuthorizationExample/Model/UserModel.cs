using System.ComponentModel.DataAnnotations;

namespace AuthenticationAnd_AuthorizationExample.Model
{
    public class UserModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        [Required]
        public string Role { get; set; }
        [Required]
        public string? SessionToken { get; set; }



    }
}
