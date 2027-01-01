export const speciesCodes = ['STARLIGHT', 'WAVE', 'SUNSET', 'FOREST'] as const;
export type Species = (typeof speciesCodes)[number];

export const stageLabels = {
  EGG: '알',
  BABY: '아기',
  INTERMEDIATE: '중간 성장',
  FINAL: '최종 진화',
} as const;
export type GrowthStage = keyof typeof stageLabels;

export const rearViews = {
  STARLIGHT: {
    EGG: require('@/assets/images/betchu/betchu_starlight_egg_back.png'),
    BABY: require('@/assets/images/betchu/betchu_starlight_baby_back.png'),
    INTERMEDIATE: require('@/assets/images/betchu/betchu_starlight_intermediate_back.png'),
    FINAL: require('@/assets/images/betchu/betchu_starlight_final_back.png'),
  },
  WAVE: {
    EGG: require('@/assets/images/betchu/betchu_wave_egg_back.png'),
    BABY: require('@/assets/images/betchu/betchu_wave_baby_back.png'),
    INTERMEDIATE: require('@/assets/images/betchu/betchu_wave_intermediate_back.png'),
    FINAL: require('@/assets/images/betchu/betchu_wave_final_back.png'),
  },
  SUNSET: {
    EGG: require('@/assets/images/betchu/betchu_sunset_egg_back.png'),
    BABY: require('@/assets/images/betchu/betchu_sunset_baby_back.png'),
    INTERMEDIATE: require('@/assets/images/betchu/betchu_sunset_intermediate_back.png'),
    FINAL: require('@/assets/images/betchu/betchu_sunset_final_back.png'),
  },
  FOREST: {
    EGG: require('@/assets/images/betchu/betchu_forest_egg_back.png'),
    BABY: require('@/assets/images/betchu/betchu_forest_baby_back.png'),
    INTERMEDIATE: require('@/assets/images/betchu/betchu_forest_intermediate_back.png'),
    FINAL: require('@/assets/images/betchu/betchu_forest_final_back.png'),
  },
} as const;

// Metro가 정적 경로에서 각 기기의 해상도에 맞는 이미지를 선택한다.
export const characters = {
  STARLIGHT: {
    name: 'Starlight',
    egg: '보랏빛 알에 별 하나가 반짝여요.',
    description: '꼬리 끝에 달린 별은 잘 때도 빛나요.',
    title: '별자리 수호자',
    EGG: require('@/assets/images/betchu/betchu_starlight_egg.png'),
    BABY: require('@/assets/images/betchu/betchu_starlight_baby_idle.png'),
    INTERMEDIATE: require('@/assets/images/betchu/betchu_starlight_intermediate_idle.png'),
    FINAL: require('@/assets/images/betchu/betchu_starlight_final_idle.png'),
    aura: require('@/assets/images/betchu/betchu_starlight_aura.png'),
    badge: require('@/assets/images/betchu/betchu_starlight_badge.png'),
  },
  WAVE: {
    name: 'Wave',
    egg: '파도 무늬에 귀를 대면 바다 소리가 나요.',
    description: '물방울을 모아 산호처럼 뿔을 키워요.',
    title: '너울의 춤꾼',
    EGG: require('@/assets/images/betchu/betchu_wave_egg.png'),
    BABY: require('@/assets/images/betchu/betchu_wave_baby_idle.png'),
    INTERMEDIATE: require('@/assets/images/betchu/betchu_wave_intermediate_idle.png'),
    FINAL: require('@/assets/images/betchu/betchu_wave_final_idle.png'),
    aura: require('@/assets/images/betchu/betchu_wave_aura.png'),
    badge: require('@/assets/images/betchu/betchu_wave_badge.png'),
  },
  SUNSET: {
    name: 'Sunset',
    egg: '해가 질 때면 알도 발그레해져요.',
    description: '해 질 녘의 빛을 꼬리와 지느러미에 담아요.',
    title: '노을빛 파수꾼',
    EGG: require('@/assets/images/betchu/betchu_sunset_egg.png'),
    BABY: require('@/assets/images/betchu/betchu_sunset_baby_idle.png'),
    INTERMEDIATE: require('@/assets/images/betchu/betchu_sunset_intermediate_idle.png'),
    FINAL: require('@/assets/images/betchu/betchu_sunset_final_idle.png'),
    aura: require('@/assets/images/betchu/betchu_sunset_aura.png'),
    badge: require('@/assets/images/betchu/betchu_sunset_badge.png'),
  },
  FOREST: {
    name: 'Forest',
    egg: '알 위에 연둣빛 새싹이 돋았어요.',
    description: '숲 냄새를 맡으면 도토리 코가 씰룩여요.',
    title: '새싹지기',
    EGG: require('@/assets/images/betchu/betchu_forest_egg.png'),
    BABY: require('@/assets/images/betchu/betchu_forest_baby_idle.png'),
    INTERMEDIATE: require('@/assets/images/betchu/betchu_forest_intermediate_idle.png'),
    FINAL: require('@/assets/images/betchu/betchu_forest_final_idle.png'),
    aura: require('@/assets/images/betchu/betchu_forest_aura.png'),
    badge: require('@/assets/images/betchu/betchu_forest_badge.png'),
  },
} as const;
