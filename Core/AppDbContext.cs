using Microsoft.EntityFrameworkCore;
using YSTECH.HR.Models;
namespace YSTECH.HR.Core;

/// <summary>
/// DB 컨텍스트 클래스
/// </summary>
public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

  // Employee 모델 등록
  public DbSet<Employee> Employees => Set<Employee>();

  // MenuItem 모델 등록
  public DbSet<MenuItem> Menus => Set<MenuItem>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Employee>().ToTable("syusr01t", "dbo");

    // 뷰 매핑 및 복합 PK 설정
    modelBuilder.Entity<MenuItem> (entity =>
    {
      entity.ToView("bihr01v_ystech", "dbo");
      entity.HasKey(m => new { m.PgmId, m.SysKind });
    });
  }
}