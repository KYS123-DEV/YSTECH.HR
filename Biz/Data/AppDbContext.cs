using Microsoft.EntityFrameworkCore;
using YSTECH.HR.Biz.Models;
using YSTECH.HR.Biz.Models.Base;

namespace YSTECH.HR.Biz.Data;

/// <summary>
/// DB 컨텍스트 클래스 (BaseModel 상속 엔티티의 등록/수정 이력 자동 기록 포함)
/// </summary>
public class AppDbContext : DbContext
{
  private readonly IHttpContextAccessor? _httpContextAccessor;

  public AppDbContext(
      DbContextOptions<AppDbContext> options,
      IHttpContextAccessor? httpContextAccessor = null) : base(options)
  {
    _httpContextAccessor = httpContextAccessor;
  }

  // Employee 모델 등록
  public DbSet<Employee> Employees => Set<Employee>();

  // Company(사업장) 모델 등록
  public DbSet<Company> Companies => Set<Company>();

  // MenuItem 모델 등록
  public DbSet<MenuItem> Menus => Set<MenuItem>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Employee>().ToTable("syusr01t", "dbo");
    modelBuilder.Entity<Company>(entity => { entity.ToTable("bicon01t", "dbo");  entity.HasKey(c => c.Site); });
    modelBuilder.Entity<MenuItem>(entity => { entity.ToView("bihr01v_ystech", "dbo"); entity.HasKey(m => new { m.PgmId, m.SysKind }); });
  }

  public override int SaveChanges(bool acceptAllChangesOnSuccess)
  {
    ApplyAuditFields();
    return base.SaveChanges(acceptAllChangesOnSuccess);
  }

  public override Task<int> SaveChangesAsync(
      bool acceptAllChangesOnSuccess,
      CancellationToken cancellationToken = default)
  {
    ApplyAuditFields();
    return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
  }

  /// <summary>
  /// BaseModel 상속 엔티티의 등록/수정 일시 및 작업자 자동 반영
  /// </summary>
  private void ApplyAuditFields()
  {
    var now = DateTime.Now;
    var currentUserId = GetCurrentUserId();

    foreach (var entry in ChangeTracker.Entries<BaseModel>())
    {
      if (entry.State == EntityState.Added)
      {
        entry.Entity.EntryDt ??= now;

        if (string.IsNullOrWhiteSpace(entry.Entity.EntryId) && currentUserId is not null)
        {
          entry.Entity.EntryId = currentUserId;
        }
      }
      else if (entry.State == EntityState.Modified)
      {
        // 수정 시 기존 등록 이력(EntryDt, EntryId) 보호
        entry.Property(e => e.EntryDt).IsModified = false;
        entry.Property(e => e.EntryId).IsModified = false;

        entry.Entity.UpdateDt = now;

        if (currentUserId is not null)
        {
          entry.Entity.UpdateId = currentUserId;
        }
      }
    }
  }

  private string? GetCurrentUserId()
  {
    var userId = _httpContextAccessor?.HttpContext?.User?.Identity?.Name?.Trim();
    if (string.IsNullOrEmpty(userId))
    {
      return null;
    }

    // DB 컬럼(entryid/updateid varchar(20)) 길이 초과 방지
    return userId.Length <= 20 ? userId : userId[..20];
  }
}
