/**
 * BaseView.cshtml 공용 스크립트
 * - ShowChkBoxes = true 시 .erp-grid 테이블에 체크박스 컬럼 자동 주입 및 전체선택/행 강조 연동
 * - ShowExcelDownload = true 시 .erp-grid 테이블을 SheetJS로 엑셀(.xlsx) 변환 다운로드
 * - 페이지당 건수 변경(changePageSize)
 * - 선택된 행 키 목록 조회(getCheckedRowKeys)
 */
window.BaseView = (function () {
  let currentConfig = {
    showChkBoxes: false,
    searchFormId: 'searchForm',
    excelFileName: '조회결과'
  };

  function createHeaderCheckCell(rowSpan) {
    const th = document.createElement('th');
    th.className = 'chk-col';
    if (rowSpan > 1) {
      th.rowSpan = rowSpan;
    }

    const input = document.createElement('input');
    input.type = 'checkbox';
    input.className = 'form-check-input chk-all';
    input.setAttribute('aria-label', '전체 선택');

    th.appendChild(input);
    return th;
  }

  function createRowCheckCell(rowKey) {
    const td = document.createElement('td');
    td.className = 'chk-col';

    const input = document.createElement('input');
    input.type = 'checkbox';
    input.className = 'form-check-input chk-row';
    input.value = rowKey ?? '';
    input.setAttribute('aria-label', '행 선택');

    td.appendChild(input);
    return td;
  }

  function bindGridCheckEvents(table) {
    const chkAll = table.querySelector('thead .chk-all');
    const rowChecks = Array.from(table.querySelectorAll('tbody .chk-row'));
    if (!chkAll) return;

    if (rowChecks.length === 0) {
      chkAll.disabled = true;
      return;
    }

    chkAll.disabled = false;

    const syncHeaderState = () => {
      const checkedCount = rowChecks.filter(item => item.checked).length;
      chkAll.checked = checkedCount === rowChecks.length;
      chkAll.indeterminate = checkedCount > 0 && checkedCount < rowChecks.length;
    };

    chkAll.addEventListener('change', () => {
      chkAll.indeterminate = false;
      rowChecks.forEach(chk => {
        chk.checked = chkAll.checked;
        chk.closest('tr')?.classList.toggle('selected-row', chk.checked);
      });
    });

    rowChecks.forEach(chk => {
      chk.addEventListener('change', () => {
        chk.closest('tr')?.classList.toggle('selected-row', chk.checked);
        syncHeaderState();
      });
    });
  }

  function initGridCheckboxes(root = document) {
    const tables = root.querySelectorAll('.base-view-body table.erp-grid:not([data-no-checkbox="true"])');

    tables.forEach(table => {
      // 이미 수동으로 체크박스를 렌더링한 테이블은 중복 주입 방지
      if (!table.querySelector('thead .chk-all')) {
        const theadRows = table.querySelectorAll('thead tr');
        if (theadRows.length > 0) {
          theadRows[0].prepend(createHeaderCheckCell(theadRows.length));
        }

        const tbodyRows = table.querySelectorAll('tbody > tr');
        tbodyRows.forEach(row => {
          const cells = row.querySelectorAll(':scope > td');
          // '조회된 데이터가 없습니다.' 같은 단일 colspan 행은 컬럼 수만 +1 보정
          if (cells.length === 1 && cells[0].hasAttribute('colspan')) {
            const currentSpan = parseInt(cells[0].getAttribute('colspan'), 10);
            if (!Number.isNaN(currentSpan)) {
              cells[0].setAttribute('colspan', String(currentSpan + 1));
            }
            return;
          }

          row.prepend(createRowCheckCell(row.dataset.rowKey));
        });
      }

      bindGridCheckEvents(table);
    });
  }

  function getCheckedRowKeys(gridSelector = '.base-view-body table.erp-grid') {
    const table = document.querySelector(gridSelector);
    if (!table) return [];

    return Array.from(table.querySelectorAll('tbody .chk-row:checked'))
      .map(chk => chk.value);
  }

  function changePageSize(size) {
    const form = document.getElementById(currentConfig.searchFormId);
    if (form) {
      let pageSizeInput = form.querySelector('input[name="pageSize"]');
      if (!pageSizeInput) {
        pageSizeInput = document.createElement('input');
        pageSizeInput.type = 'hidden';
        pageSizeInput.name = 'pageSize';
        form.appendChild(pageSizeInput);
      }
      pageSizeInput.value = size;
      form.submit();
      return;
    }

    const url = new URL(window.location.href);
    url.searchParams.set('pageSize', size);
    url.searchParams.set('page', '1');
    window.location.href = url.toString();
  }

  function formatDateStamp(date) {
    const y = date.getFullYear();
    const m = String(date.getMonth() + 1).padStart(2, '0');
    const d = String(date.getDate()).padStart(2, '0');
    return `${y}${m}${d}`;
  }

  function downloadExcel(customOptions) {
    if (typeof window.XLSX === 'undefined') {
      alert('엑셀 변환 라이브러리(SheetJS)를 불러오지 못했습니다. 네트워크 연결을 확인해 주세요.');
      return;
    }

    const opts = typeof customOptions === 'string'
      ? { fileName: customOptions }
      : (customOptions || {});

    const tableSelector = opts.tableSelector || '.base-view-body table.erp-grid';
    const table = document.querySelector(tableSelector);
    if (!table) {
      alert('엑셀로 변환할 테이블을 찾을 수 없습니다.');
      return;
    }

    const dataRows = Array.from(table.querySelectorAll('tbody > tr')).filter(row => {
      const cells = row.querySelectorAll(':scope > td');
      return !(cells.length === 1 && cells[0].hasAttribute('colspan'));
    });

    if (dataRows.length === 0) {
      alert('다운로드할 데이터가 없습니다.');
      return;
    }

    // 원본 테이블을 건드리지 않고 복제한 뒤 체크박스 컬럼(.chk-col)은 엑셀에서 제외
    const clonedTable = table.cloneNode(true);
    clonedTable.querySelectorAll('.chk-col').forEach(el => el.remove());

    const baseName = (opts.fileName || currentConfig.excelFileName || '조회결과').trim();
    const sheetName = (opts.sheetName || baseName)
      .replace(/[\\/?*[\]:]/g, '')
      .slice(0, 31) || '조회결과';

    const fileName = baseName.toLowerCase().endsWith('.xlsx')
      ? baseName
      : `${baseName}_${formatDateStamp(new Date())}.xlsx`;

    // raw: true로 사원번호 앞자리 0이나 날짜 문자열이 임의 변환되지 않도록 유지
    const wb = window.XLSX.utils.table_to_book(clonedTable, { sheet: sheetName, raw: true });
    window.XLSX.writeFile(wb, fileName);
  }

  function init(config) {
    currentConfig = Object.assign({}, currentConfig, config || {});

    if (currentConfig.showChkBoxes) {
      initGridCheckboxes(document);
    }
  }

  return {
    init,
    initGridCheckboxes,
    getCheckedRowKeys,
    changePageSize,
    downloadExcel
  };
})();

// 개별 화면에서 간편하게 호출할 수 있는 전역 헬퍼
function changePageSize(size) {
  window.BaseView.changePageSize(size);
}

function getCheckedRowKeys(gridSelector) {
  return window.BaseView.getCheckedRowKeys(gridSelector);
}

// 기본 엑셀 다운로드 핸들러 (개별 화면의 Scripts 섹션에서 재정의 가능)
function downloadExcel(options) {
  window.BaseView.downloadExcel(options);
}
