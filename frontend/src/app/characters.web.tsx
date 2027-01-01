import { Button } from '@astryxdesign/core/Button';
import { HStack } from '@astryxdesign/core/HStack';
import { ToggleButton } from '@astryxdesign/core/ToggleButton';
import { VStack } from '@astryxdesign/core/VStack';
import { ArrowPathIcon, ChevronLeftIcon } from '@heroicons/react/24/outline';
import Head from 'expo-router/head';
import { useState } from 'react';

import { characters, type Species, speciesCodes, stageLabels } from '@/features/betchu/characters';
import { steps } from '@/features/betchu/growth';
import { Picture, Portrait, Stage } from '@/features/betchu/stage.web';

export default function CharacterGallery() {
  const [species, setSpecies] = useState<Species>('STARLIGHT');
  const [rear, setRear] = useState(false);
  const [step, setStep] = useState<(typeof steps)[number]>(steps[1]);
  const pet = characters[species];
  const mastered = 'showAura' in step && step.showAura;
  const stage = mastered ? '숙련' : stageLabels[step.stage];
  return (
    <>
      <Head>
        <title>배츄 도감 | BETCHU</title>
      </Head>
      <Stage species={species}>
        <header className="album-head">
          <nav aria-label="홈으로 돌아가기">
            <Button
              label="홈으로 돌아가기"
              href="/"
              size="lg"
              isIconOnly
              icon={<ChevronLeftIcon />}
            />
          </nav>
          <h1 className="candy">배츄 도감</h1>
          <HStack className="turn">
            <Button
              label={rear ? '앞모습' : '뒷모습'}
              icon={<ArrowPathIcon />}
              size="lg"
              onClick={() => setRear(!rear)}
            />
          </HStack>
        </header>
        <fieldset className="picker species" aria-label="배츄 고르기">
          {speciesCodes.map((code) => (
            <ToggleButton
              key={code}
              label={characters[code].name}
              isPressed={species === code}
              onPressedChange={() => setSpecies(code)}
            >
              <HStack as="span" hAlign="center" vAlign="center" gap={1} className="species-label">
                <Picture source={characters[code].BABY} />
                <span lang="en">{characters[code].name}</span>
              </HStack>
            </ToggleButton>
          ))}
        </fieldset>
        <VStack hAlign="center" gap={0} className="profile" aria-live="polite" aria-atomic="true">
          <Portrait species={species} stage={step.stage} aura={mastered} rear={rear} />
          <h2>
            <strong className="candy" lang="en">
              {pet.name}
            </strong>
            <small>{stage}</small>
          </h2>
          {mastered ? (
            <HStack vAlign="center" gap={2} className="reward">
              <Picture source={pet.badge} />
              {pet.title}
            </HStack>
          ) : (
            <p>{step.stage === 'EGG' ? pet.egg : pet.description}</p>
          )}
        </VStack>
        <fieldset className="picker growth">
          <legend>인정받은 횟수</legend>
          {steps.map((item) => (
            <ToggleButton
              key={item.label}
              label={item.label + ' · ' + item.caption}
              isPressed={step === item}
              onPressedChange={() => setStep(item)}
            >
              <VStack as="span" hAlign="center" gap={0}>
                {item.label}
                <small>{item.caption}</small>
              </VStack>
            </ToggleButton>
          ))}
        </fieldset>
      </Stage>
    </>
  );
}
