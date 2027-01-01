import type { Species } from './characters';

const theme = {
  ivory: '#fffef8',
  white: '#ffffff',
  amber: '#ec922d',
  honey: '#ffcb4a',
  lemon: '#fff7a4',
  pink: '#ffac9c',
  blush: '#ffeae1',
  rose: '#de7190',
  // Every three-stop ramp goes from the lit surface to its outer edge.
  default: {
    sky: ['#a8defb', '#e2f7ff', '#fffeec'],
    cloud: ['#ffffff', '#fffefb', '#c8e0f2'],
    hills: ['#efffe1', '#afe5c8', '#74c6bd'],
    turf: ['#fffddb', '#e6f6ad', '#b1dc81'],
    leaf: ['#f4ffc0', '#aadd66', '#57aa70'],
    shade: '#779d53',
  },
  STARLIGHT: {
    sky: ['#cabafa', '#ebe4ff', '#fff4ee'],
    cloud: ['#ffffff', '#fff9fa', '#d3c5ef'],
    hills: ['#fff2ff', '#d7cbee', '#aaa3df'],
    turf: ['#fff7ee', '#efe3ff', '#d0bced'],
    leaf: ['#fcf8ff', '#c8aaf9', '#8773d4'],
    shade: '#85619f',
  },
  WAVE: {
    sky: ['#88ddfa', '#cef9ff', '#fffef0'],
    cloud: ['#ffffff', '#fcffff', '#b2e5f4'],
    hills: ['#f3fffb', '#a8eaec', '#6bbadb'],
    turf: ['#f6fff3', '#c3f6ee', '#90dfed'],
    leaf: ['#fbffd3', '#6ee7d7', '#2faab6'],
    shade: '#3e92ac',
  },
  SUNSET: {
    sky: ['#ffb79f', '#ffe4bd', '#fff9da'],
    cloud: ['#ffffff', '#fff9ee', '#f8c2b8'],
    hills: ['#fff5cb', '#ffcfad', '#e5909d'],
    turf: ['#fff7d5', '#ffdea8', '#ffa998'],
    leaf: ['#fff4b2', '#ffa575', '#d46b62'],
    shade: '#b66149',
  },
  FOREST: {
    sky: ['#a6e6d0', '#dffbdf', '#ffffde'],
    cloud: ['#ffffff', '#fffff3', '#bee8dc'],
    hills: ['#eaffbf', '#a9df9f', '#69bba2'],
    turf: ['#fcffcb', '#d4f297', '#94d581'],
    leaf: ['#efff99', '#88d157', '#349c6b'],
    shade: '#4f9058',
  },
} as const;

export function Habitat({ species }: { species?: Species }) {
  const palette = theme[species ?? 'default'];
  // The router may give the server and client different React tree prefixes.
  // There is one garden per route, so use its stable name for SVG fragment links.
  const key = 'meadow' + (species ?? 'home');
  const ref = (label: string) => '#' + key + label;
  const fill = (label: string) => 'url(' + ref(label) + ')';
  const stops = (ramp: readonly string[], middle = '56%') => (
    <>
      <stop stopColor={ramp[0]} />
      <stop offset={middle} stopColor={ramp[1]} />
      <stop offset="1" stopColor={ramp[2]} />
    </>
  );

  return (
    <svg
      width="100%"
      height="100%"
      viewBox="0 0 1600 850"
      preserveAspectRatio="none"
      aria-hidden="true"
      focusable="false"
      style={{ pointerEvents: 'none', display: 'block' }}
    >
      <style>{`
        .${key} { transform-box: fill-box; transform-origin: center; }
        @media (max-aspect-ratio: 7/5) { .${key} { transform: scale(1.22,.88); } }
        @media (max-aspect-ratio: 1/1) { .${key} { transform: scale(1.66,.74); } }
        @media (max-aspect-ratio: 2/3) { .${key} { transform: scale(2.32,.63); } }
        @media (min-aspect-ratio: 12/5) { .${key} { transform: scale(.9,1.25); } }
      `}</style>
      <defs>
        <linearGradient id={key + 'sky'} x2="0" y2="100%">
          {stops(palette.sky, '44%')}
        </linearGradient>
        <radialGradient id={key + 'day'} cx=".5" cy=".48" r=".54">
          <stop stopColor={theme.ivory} stopOpacity=".92" />
          <stop offset="1" stopColor={theme.ivory} stopOpacity="0" />
        </radialGradient>
        <radialGradient id={key + 'cloud'} cx=".43" cy=".27" r=".76">
          {stops(palette.cloud, '50%')}
        </radialGradient>
        <linearGradient id={key + 'mist'} x2="0" y2="100%">
          <stop stopColor={theme.white} />
          <stop offset=".58" stopColor={palette.cloud[1]} />
          <stop offset="1" stopColor={palette.cloud[2]} />
        </linearGradient>
        <radialGradient id={key + 'hill'} cx=".4" cy=".03" r=".82">
          {stops(palette.hills, '40%')}
        </radialGradient>
        <radialGradient id={key + 'lawn'} cx=".5" cy=".1" r=".8">
          {stops(palette.turf, '67%')}
        </radialGradient>
        <radialGradient id={key + 'shadow'}>
          <stop stopColor={palette.shade} stopOpacity=".58" />
          <stop offset="1" stopColor={palette.shade} stopOpacity="0" />
        </radialGradient>
        <radialGradient id={key + 'sprout'} cx=".33" cy=".19" r=".85">
          {stops(palette.leaf)}
        </radialGradient>
        <radialGradient id={key + 'gold'} cx=".32" cy=".17" r=".89">
          {stops([theme.lemon, theme.honey, theme.amber])}
        </radialGradient>
        <radialGradient id={key + 'petals'} cx=".41" cy=".23" r=".77">
          {stops([theme.blush, theme.pink, theme.rose])}
        </radialGradient>
        <g id={key + 'puff'}>
          <path
            fill={fill('mist')}
            d="M-178 18Q-177-14-129-17C-118-88-12-84 22-48C90-75 101-25 117-22C177-21 200 42 140 53C79 64-99 61-144 51Q-181 45-178 18"
          />
          <ellipse cx="-54" cy="-12" rx="82" ry="72" fill={fill('cloud')} />
          <ellipse cx="41" cy="7" rx="72" ry="55" fill={fill('cloud')} />
          <ellipse cx="-120" cy="19" rx="59" ry="36" fill={fill('cloud')} />
          <ellipse cx="112" cy="21" rx="60" ry="33" fill={fill('cloud')} />
        </g>
        <g id={key + 'buds'}>
          <ellipse cx="5" cy="2" rx="66" ry="13" fill={fill('shadow')} />
          <ellipse
            cx="-16"
            cy="-17"
            rx="15"
            ry="33"
            transform="rotate(-49 -16 -17)"
            fill={fill('sprout')}
          />
          <ellipse
            cx="21"
            cy="-24"
            rx="19"
            ry="41"
            transform="rotate(39 21 -24)"
            fill={fill('sprout')}
          />
          <ellipse cy="-11" rx="12" ry="22" transform="rotate(-15)" fill={fill('sprout')} />
        </g>
        <g id={key + 'bloom'}>
          <use href={ref('buds')} />
          <path d="M2-13Q8-39 1-66" stroke={palette.leaf[2]} strokeWidth="9" fill="none" />
          <g transform="translate(0 -68)">
            {[0, 72, 144, 216, 288].map((angle) => (
              <ellipse key={angle} cy="-21" rx="16" ry="22" transform={`rotate(${angle})`} />
            ))}
            <circle r="17" fill={fill('gold')} />
          </g>
        </g>
        <path
          id={key + 'star'}
          d="M0-27C4-27 3-5 19-3Q29 0 18 4C5 5 3 26 0 26S-4 6-19 4Q-30 0-19-3C-4-5-4-27 0-27Z"
        />
      </defs>
      <rect width="1600" height="850" fill={fill('sky')} />
      <rect width="1600" height="740" fill={fill('day')} />
      <g className={key}>
        <use href={ref('puff')} transform="translate(91 144) scale(1.14)" />
      </g>
      <g className={key}>
        <use href={ref('puff')} transform="translate(1501 201) scale(-1.28 1.28)" />
      </g>
      <g className={key} opacity=".77">
        <use href={ref('puff')} transform="translate(1228 92) scale(.46)" />
      </g>
      <g className={key} opacity=".7">
        <use href={ref('puff')} transform="translate(331 282) scale(.38)" />
      </g>
      {[
        [302, 150, 0.65],
        [416, 210, 0.36],
        [1316, 292, 0.5],
        [1123, 161, 0.7],
        [175, 325, 0.42],
        [1497, 102, 0.55],
      ].map(([x, y, s], i) => (
        <g key={x} className={key}>
          <use
            href={ref('star')}
            transform={`translate(${x} ${y}) scale(${s})`}
            fill={i % 2 === 0 || species === 'STARLIGHT' ? fill('gold') : theme.ivory}
          />
        </g>
      ))}
      <g opacity=".61">
        <ellipse cx="215" cy="627" rx="311" ry="226" fill={fill('hill')} />
        <ellipse cx="1348" cy="663" rx="316" ry="232" fill={fill('hill')} />
      </g>
      <ellipse cx="-50" cy="689" rx="330" ry="322" fill={fill('hill')} />
      <ellipse cx="1610" cy="675" rx="265" ry="312" fill={fill('hill')} />
      <ellipse cx="304" cy="660" rx="302" ry="156" fill={fill('hill')} />
      <ellipse cx="1258" cy="674" rx="283" ry="148" fill={fill('hill')} />
      <ellipse cx="75" cy="658" rx="193" ry="160" fill={fill('sprout')} />
      <ellipse cx="1560" cy="663" rx="234" ry="184" fill={fill('sprout')} />
      <path d="M0 605Q341 550 805 572T1600 583V850H0Z" fill={fill('lawn')} />
      <path d="M0 749Q152 691 335 739Q176 715 0 794Z" fill={palette.turf[1]} opacity=".55" />
      <path
        d="M1600 674Q1452 647 1290 700Q1497 655 1600 708Z"
        fill={palette.turf[1]}
        opacity=".52"
      />
      <g className={key}>
        <use href={ref('buds')} transform="translate(55 635) scale(.81)" />
      </g>
      <g className={key}>
        <use
          href={ref('bloom')}
          transform="translate(182 751) rotate(-12) scale(.94)"
          fill={fill('cloud')}
        />
      </g>
      <g className={key}>
        <use
          href={ref('bloom')}
          transform="translate(245 756) rotate(12) scale(.58)"
          fill={fill('petals')}
        />
      </g>
      <g className={key}>
        <use href={ref('buds')} transform="translate(401 816) scale(.55)" />
      </g>
      <g className={key}>
        <use href={ref('buds')} transform="translate(1455 731) scale(-.85 .85)" />
      </g>
      <g className={key}>
        <use
          href={ref('bloom')}
          transform="translate(1516 717) rotate(12) scale(1.14)"
          fill={fill('petals')}
        />
      </g>
      <g className={key}>
        <use
          href={ref('bloom')}
          transform="translate(1278 787) rotate(-7) scale(.64)"
          fill={fill('cloud')}
        />
      </g>
    </svg>
  );
}
