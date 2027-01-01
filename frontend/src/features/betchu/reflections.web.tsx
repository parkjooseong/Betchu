// A high softbox lights the raised Hangul and the translucent colored trim.
export function Reflections() {
  return (
    <svg width="0" height="0" aria-hidden="true" focusable="false" style={{ position: 'absolute' }}>
      <defs>
        <filter id="letter-light" colorInterpolationFilters="sRGB">
          <feGaussianBlur in="SourceAlpha" stdDeviation="0.9" result="shape" />
          <feSpecularLighting
            in="shape"
            surfaceScale="3"
            specularConstant="0.68"
            specularExponent="12"
            result="shine"
          >
            <feDistantLight azimuth="236" elevation="49" />
          </feSpecularLighting>
          <feComposite in="shine" in2="SourceGraphic" operator="atop" />
        </filter>
        <filter id="candy-shell" colorInterpolationFilters="sRGB">
          {/* Green minus blue isolates lime and gold, the reverse selects lilac.
              The threshold leaves the pearl-white vinyl and the black eyes intact. */}
          <feColorMatrix
            in="SourceGraphic"
            values="0 0 0 0 1  0 0 0 0 1  0 0 0 0 1  0 3.8 -3.8 0 -.19"
            result="lime"
          />
          <feColorMatrix
            in="SourceGraphic"
            values="0 0 0 0 1  0 0 0 0 1  0 0 0 0 1  0 -4.6 4.6 0 -.2"
            result="lilac"
          />
          <feComposite in="lime" in2="lilac" operator="over" result="paint" />
          <feComposite in="paint" in2="SourceAlpha" operator="in" result="trim" />
          <feComponentTransfer in="trim" result="transmission">
            <feFuncA type="linear" slope=".24" />
          </feComponentTransfer>
          <feComposite in="SourceGraphic" in2="transmission" operator="out" result="tinted" />
          <feGaussianBlur in="trim" stdDeviation="2.2" result="rounded" />
          <feSpecularLighting
            in="rounded"
            surfaceScale="5"
            specularConstant=".85"
            specularExponent="18"
            result="gloss"
          >
            <feDistantLight azimuth="234" elevation="47" />
          </feSpecularLighting>
          <feComposite in="gloss" in2="trim" operator="in" result="highlights" />
          <feComposite in="highlights" in2="tinted" operator="atop" />
        </filter>
      </defs>
    </svg>
  );
}
