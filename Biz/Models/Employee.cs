using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using YSTECH.HR.Biz.Models.Base;

namespace YSTECH.HR.Biz.Models
{
  [Table("syusr01t", Schema = "dbo")]
  public class Employee : BaseModel
  {
    [Key]
    [Column("userid")]
    [MaxLength(20)]
    public string UserId { get; set; } = string.Empty;

    [Column("usernm")]
    [MaxLength(30)]
    public string? UserNm { get; set; }

    [Column("site")]
    [MaxLength(1)]
    public string Site { get; set; } = "1"; // NOT NULL 컬럼이므로 기본값 지정 권장

    [Column("status")]
    [MaxLength(5)]
    public string? Status { get; set; }

    [Column("empno")]
    [MaxLength(11)]
    public string? EmpNo { get; set; }

    [Column("password")]
    public byte[]? Password { get; set; }

    [Column("failcnt")]
    public short? FailCnt { get; set; }

    [Column("logindt")]
    [MaxLength(14)]
    public string? LoginDt { get; set; }

    [Column("logoutdt")]
    [MaxLength(14)]
    public string? LogoutDt { get; set; }
  }
}
