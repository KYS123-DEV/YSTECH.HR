namespace YSTECH.HR.Biz.DTOs.Menu;

public class MenuItemDto
{
  public string PgmId { get; init; } = string.Empty;
  public string SysKind { get; init; } = string.Empty;
  public string? PgmNm { get; init; }
  public string? PgmDesc { get; init; }
  public string? ParentId { get; init; }
  public string? PgmKind { get; init; }
  public short LevelNo { get; init; }
  public short SeqNo { get; init; }
  public string? Url { get; init; }
}
