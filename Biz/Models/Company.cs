using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YSTECH.HR.Biz.Models;

[Table("bicon01t", Schema = "dbo")]
public class Company
{
  [Key]
  [Column("site")]
  public string Site { get; set; } = string.Empty;

  [Column("companynm")]
  public string? CompanyNm { get; set; }
}
