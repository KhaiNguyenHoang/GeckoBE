namespace GeckoBE.Models;

public class Order : BaseModel
{
  public string? UserId { get; set; }
  public string? ProductId { get; set; }
  public string? CategoryId { get; set; }
  public int Quantity { get; set; }
}
