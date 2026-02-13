using Microsoft.AspNetCore.Identity;

namespace GeckoBE.Models;

public class User : IdentityUser<int>
{
  public string? FirstName { get; set; }
  public string? LastName { get; set; }
  public bool IsEmailConfirmed { get; set; }
}
