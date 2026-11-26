function selectTopMenu(pgmId) {
  // 상단 메뉴 활성화 표시
  document.querySelectorAll('.top-menu-btn').forEach(btn => {
    btn.classList.toggle('active', btn.dataset.pgmId === pgmId);
    btn.addEventListener('mouseenter', () => { btn.style.transform = 'translateY(-1px)'; });
    btn.addEventListener('mouseleave', () => { btn.style.transform = 'translateY(0)'; });
  });

  // 해당 부모ID를 가진 좌측 자식 메뉴 그룹만 표시
  document.querySelectorAll('.submenu-group').forEach(group => {
    group.classList.toggle('d-none', group.dataset.parentId !== pgmId);
  });

  sessionStorage.setItem('activeTopMenuId', pgmId);
}

// 페이지 로드 시 현재 URL에 맞는 상위/하위 메뉴 자동 선택
document.addEventListener('DOMContentLoaded', () => {
  const currentPath = window.location.pathname.toLowerCase();
  let matchedParentId = null;

  document.querySelectorAll('.left-menu-link').forEach(link => {
    const href = link.getAttribute('href')?.toLowerCase();
    if (href && href !== '#' && currentPath.startsWith(href)) {
      link.classList.add('active');
      matchedParentId = link.closest('.submenu-group')?.dataset.parentId;
    }
  });

  const savedId = sessionStorage.getItem('activeTopMenuId');
  const firstTopId = document.querySelector('.top-menu-btn')?.dataset.pgmId;
  const targetId = matchedParentId || savedId || firstTopId;

  if (targetId) {
    selectTopMenu(targetId);
  }
});