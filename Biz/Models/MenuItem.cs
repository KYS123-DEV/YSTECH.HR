using System.ComponentModel.DataAnnotations.Schema;

namespace YSTECH.HR.Biz.Models;

public class MenuItem
{
  [Column("pgmid")]
  public string PgmId { get; set; } = string.Empty;

  [Column("syskind")]
  public string SysKind { get; set; } = string.Empty;

  [Column("pgmnm")]
  public string? PgmNm { get; set; }

  [Column("pgmdesc")]
  public string? PgmDesc { get; set; }

  [Column("parentid")]
  public string? ParentId { get; set; }

  [Column("pgmkind")]
  public string? PgmKind { get; set; }

  [Column("levelno")]
  public short LevelNo { get; set; }

  [Column("seqno")]
  public short SeqNo { get; set; }

  [Column("url")]
  public string? Url { get; set; }
}