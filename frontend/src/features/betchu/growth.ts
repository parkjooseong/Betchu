// 숙련은 최종 진화 모습에 오라와 칭호를 더한 미리보기다.
export const steps = [
  { label: '알', stage: 'EGG', caption: '선택' },
  { label: '아기', stage: 'BABY', caption: '첫 부화' },
  { label: '중간', stage: 'INTERMEDIATE', caption: '20회' },
  { label: '최종', stage: 'FINAL', caption: '40회' },
  { label: '숙련', stage: 'FINAL', caption: '60회', showAura: true },
] as const;
