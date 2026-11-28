using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YSTECH.HR.Biz.Models.Base
{
  public abstract class BaseModel
  {
    [Column("entrydt")]
    public DateTime? EntryDt { get; set; }

    [Column("entryid")]
    [MaxLength(20)]
    public string? EntryId { get; set; }

    [Column("updatedt")]
    public DateTime? UpdateDt { get; set; }

    [Column("updateid")]
    [MaxLength(20)]
    public string? UpdateId { get; set; }
  }
}
