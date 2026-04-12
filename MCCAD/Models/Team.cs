using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace MCCAD.Models;

public class Team
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }

    public string Description { get; set; } = "";
    [ForeignKey(nameof(Creator))]
    public int CreatorId { get; set; }
    public virtual User Creator { get; set; }
    public int MemberCount => CadDBContext.Instance.Memberships.Count(i => i.TeamId == Id);
    public DateTime CreatedAt { get; set; } = DateTime.Now.ToUniversalTime();
}