import { Button } from '@astryxdesign/core/Button';
import { HStack } from '@astryxdesign/core/HStack';
import { VStack } from '@astryxdesign/core/VStack';
import { BookOpenIcon, ChevronDownIcon } from '@heroicons/react/24/outline';
import Head from 'expo-router/head';

import { env } from '@/config/env';
import { characters, speciesCodes } from '@/features/betchu/characters';
import { Picture, Portrait, Stage } from '@/features/betchu/stage.web';

export default function HomeScreen() {
  return (
    <>
      <Head>
        <title>BETCHU | 우리 둘의 베팅 몬스터</title>
      </Head>
      <Stage>
        <VStack as="header" hAlign="center" gap={2} className="mast">
          <h1 className="wordmark" lang="en">
            BETCHU
          </h1>
          <p className="candy">우리 둘의 베팅 몬스터</p>
        </VStack>
        <ul className="friends" aria-label="네 배츄와 알">
          {speciesCodes.map((code) => (
            <li key={code} data-friend={code}>
              <Portrait species={code} stage="FINAL" />
              <HStack hAlign="center" vAlign="center" className="signature">
                <Picture source={characters[code].EGG} />
                <strong className="candy" lang="en">
                  {characters[code].name}
                </strong>
              </HStack>
            </li>
          ))}
        </ul>
        <VStack hAlign="center" gap={3} className="entry">
          <Button
            variant="primary"
            size="lg"
            href="/characters"
            label="배츄 도감 열기"
            icon={<BookOpenIcon className="book" aria-hidden="true" />}
          />
        </VStack>
      </Stage>
      <footer className="environment">
        <details>
          <summary>
            개발 환경 정보 <ChevronDownIcon aria-hidden="true" />
          </summary>
          <VStack gap={2}>
            <h2>개발 환경 준비 완료</h2>
            <ul>
              <li>Expo SDK 57, React Native 0.86</li>
              <li>TanStack Query, Zustand, React Hook Form, Zod</li>
              <li>OpenAPI fetch client, SecureStore, Notifications</li>
            </ul>
            <dl>
              <dt>앱 환경</dt>
              <dd>{env.appEnv}</dd>
              <dt>API</dt>
              <dd>{env.apiBaseUrl}</dd>
            </dl>
          </VStack>
        </details>
      </footer>
    </>
  );
}
