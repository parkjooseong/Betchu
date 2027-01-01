# BETCHU Frontend

Expo SDK 57과 React Native 0.86으로 구성한 BETCHU 모바일 앱입니다.

## 배츄 웹 도감

의존성을 설치하고 `pnpm build:web`으로 정적 파일을 만든 뒤 `pnpm preview:web`을 실행합니다. [홈](http://127.0.0.1:4287/)에서 **배츄 도감 열기**를 누르거나 [도감](http://127.0.0.1:4287/characters)에 바로 들어갈 수 있습니다. 정적 서버에 올릴 때는 확장자가 없는 `/characters` 요청을 `characters.html`로 연결합니다.

- 웹은 `src/app/index.web.tsx`와 `src/app/characters.web.tsx`를 사용합니다. 앱과 웹은 `src/features/betchu`의 캐릭터 이미지 목록과 성장 단계를 공유합니다.
- 웹에서는 네 종의 다섯 가지 모습을 미리 봅니다. 약속을 보내고 승인해 배츄를 키우는 게임은 [Unity 프로젝트](../unity/README.md)에서 실행합니다.
- 화면 배경은 `habitat.web.tsx`에서 캐릭터마다 하늘과 언덕 색을 바꿉니다. 버튼과 글꼴의 공통 테마를 수정할 때는 `src/themes/betchu/betchuTheme.ts`를 편집하고 `pnpm theme:build`로 다시 생성합니다.
- **뒷모습**을 누르면 선택한 성장 단계의 뒤를 봅니다. **앞모습**으로 돌아가기 전까지 다른 배츄나 단계를 선택해도 방향이 유지됩니다.
- BETCHU 로고와 영문 이름은 Stars Regular, 한글은 카페24 써라운드입니다. 로컬 미리보기의 `fonts` 폴더에 두 글꼴과 카페24의 OFL 문서가 있습니다. Stars는 제공된 파일에 별도 라이선스 문서가 없어 외부 배포 전 확인이 필요합니다.

## 요구 환경

- Node.js 24 LTS
- Corepack
- pnpm 10.34.5
- Android Studio 또는 iOS용 macOS·Xcode

## 처음 실행

```bash
corepack enable
corepack install
cp .env.example .env.local
pnpm install --frozen-lockfile
pnpm start
```

Android Emulator에서 로컬 백엔드에 연결할 때는 `.env.local`의 API 주소를
`http://10.0.2.2:8080/api/v1`로 변경합니다.

## 품질 검사

```bash
pnpm lint
pnpm typecheck
pnpm test
pnpm format:check
```

## 주요 구조

```text
src/app          Expo Router 화면
src/api          OpenAPI 기반 API client와 생성 타입
src/config       공개 환경변수 검증
src/providers    QueryClient 등 앱 전역 provider
src/theme        디자인 토큰
```

`EXPO_PUBLIC_` 변수는 앱 번들에 포함되므로 비밀값을 넣지 않습니다.
