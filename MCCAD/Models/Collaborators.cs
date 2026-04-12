using System.ComponentModel.DataAnnotations.Schema;

namespace MCCAD.Models;


public class Collaborators
{
    public int Id { get; set; }
    [ForeignKey(nameof(User))]
    public int UserId { get; set; }
    public virtual User User { get; set; }
    [ForeignKey(nameof(Drawing))]
    public int DrawingId { get; set; }
    public virtual Drawing Drawing { get; set; }
}