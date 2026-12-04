namespace YSTECH.HR.Web.ViewModels.Shared;

/// <summary>
/// BaseView.cshtml에서 공용 UI 요소의 표시 여부와 동작을 제어하는 옵션 클래스.
/// 모든 공용 요소의 표시 여부 기본값은 false이며, 필요한 화면에서 true로 설정하여 활성화합니다.
/// </summary>
public class BaseViewOptions
{
  public const string ViewDataKey = "BaseViewOptions";

  /// <summary>그리드 좌측 체크박스 컬럼 표시 여부 (기본값: false)</summary>
  public bool ShowChkBoxes { get; init; } = false;

  /// <summary>상단 검색조건 영역 표시 여부 (기본값: false)</summary>
  public bool ShowSearchArea { get; init; } = false;

  /// <summary>검색조건 영역 내 조회 / 초기화 버튼 표시 여부 (기본값: false)</summary>
  public bool ShowSearchButtons { get; init; } = false;

  /// <summary>본문 상단 우측 엑셀 다운로드 버튼 표시 여부 (기본값: false)</summary>
  public bool ShowExcelDownload { get; init; } = false;

  /// <summary>검색 결과 총 건수 (값을 지정하면 좌측 상단에 '검색 결과 (총 N건)' 표시)</summary>
  public int? TotalCount { get; init; }

  /// <summary>검색 폼 HTML ID (기본값: searchForm)</summary>
  public string SearchFormId { get; init; } = "searchForm";

  /// <summary>검색 폼 submit 대상 URL (미지정 시 현재 요청 경로 사용)</summary>
  public string? SearchFormAction { get; init; }

  /// <summary>초기화 버튼 이동 URL (미지정 시 현재 요청 경로 사용)</summary>
  public string? ResetUrl { get; init; }

  /// <summary>엑셀 다운로드 버튼 클릭 시 실행할 JS 핸들러 (기본값: downloadExcel())</summary>
  public string ExcelDownloadHandler { get; init; } = "downloadExcel()";

  /// <summary>엑셀 다운로드 기본 파일명 (미지정 시 화면 Title 또는 '조회결과' 사용)</summary>
  public string? ExcelFileName { get; init; }
}
