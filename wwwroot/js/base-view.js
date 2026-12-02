/**
 * BaseView.cshtml 공용 스크립트
 * - ShowChkBoxes = true 시 .erp-grid 테이블에 체크박스 컬럼 자동 주입 및 전체선택/행 강조 연동
 * - 페이지당 건수 변경(changePageSize)
 * - 선택된 행 키 목록 조회(getCheckedRowKeys)
 */
window.BaseView = (function () {
  let currentConfig = {
    showChkBoxes: false,
    searchFormId: 'searchForm'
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
    changePageSize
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
function downloadExcel() {
  alert('엑셀 다운로드 로직이 연결되지 않았습니다.');
}
