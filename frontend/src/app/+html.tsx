import type { PropsWithChildren } from 'react';

export default function Root({ children }: PropsWithChildren) {
  return (
    <html lang="ko" className="overflow-x-clip">
      <head>
        <meta charSet="utf-8" />
        <link
          rel="preload"
          as="font"
          href="/fonts/Stars-Regular.ttf"
          type="font/ttf"
          crossOrigin="anonymous"
        />
        <link
          rel="preload"
          as="font"
          href="/fonts/Cafe24Ssurround.woff2"
          type="font/woff2"
          crossOrigin="anonymous"
        />
        <link rel="stylesheet" href="/fonts/faces.css" />
        <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
        <meta
          name="description"
          content="Starlight, Wave, Sunset, Forest. 네 배츄가 알에서 깨어나 자라는 과정을 담은 도감입니다."
        />
      </head>
      <body className="overflow-x-clip">{children}</body>
    </html>
  );
}
