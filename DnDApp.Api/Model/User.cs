using Microsoft.AspNetCore.Identity;

namespace DnDApp.Api.Model
{
    public class User : IdentityUser<int>
    {
        public string? Icon { get; set; }
        public string? Description { get; set; }
    }
}
