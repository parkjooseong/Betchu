import '@astryxdesign/core/reset.css';
import '@astryxdesign/core/astryx.css';
import { Theme } from '@astryxdesign/core/theme';
import { Asset } from 'expo-asset';
import { type CSSProperties, type PropsWithChildren } from 'react';

import { characterPalettes, colors } from '@/theme/tokens';
import { betchuTheme } from '@/themes/betchu/betchu';
import '@/themes/betchu/betchu.css';

import { characters, rearViews, type Species, type GrowthStage } from './characters';
import { Habitat } from './habitat.web';
import { Reflections } from './reflections.web';
import './stage.css';

export function Stage({ species, children }: PropsWithChildren<{ species?: Species }>) {
  const palette = species ? characterPalettes[species] : null;
  const style = {
    '--pet-ink': palette?.ink ?? colors.brandStrong,
    '--pet-sky': palette?.sky ?? colors.brandSoft,
    '--pet-halo': palette?.halo ?? colors.border,
    '--starlight-ink': characterPalettes.STARLIGHT.ink,
    '--wave-ink': characterPalettes.WAVE.ink,
    '--sunset-ink': characterPalettes.SUNSET.ink,
    '--forest-ink': characterPalettes.FOREST.ink,
  } as CSSProperties;

  return (
    <Theme theme={betchuTheme}>
      <main className="betchu" style={style} data-pet={species}>
        <Reflections />
        <section className={species ? 'scene album' : 'scene garden'}>
          <Habitat species={species} />
          {children}
        </section>
      </main>
    </Theme>
  );
}

// Use the same Metro modules and transparent layers as the native app. Keep the
// artwork in the server markup so it is visible before React hydrates the controls.
export function Picture({ source, full = false }: { source: number; full?: boolean }) {
  const { uri } = Asset.fromModule(source);
  // Metro emits all three scales. The full gallery uses up to 544 CSS pixels.
  const url = __DEV__ ? uri : uri.replace(/(?:@[23]x)?\.png$/, full ? '@3x.png' : '.png');
  return <img src={url} draggable={false} alt="" />;
}

export function Portrait({
  species,
  stage,
  aura = false,
  rear = false,
}: {
  species: Species;
  stage: GrowthStage;
  aura?: boolean;
  rear?: boolean;
}) {
  const pet = characters[species];
  return (
    <figure
      className="portrait"
      data-stage={stage}
      data-character={species}
      data-facing={rear ? 'back' : 'front'}
      role="img"
      aria-label={pet.name + (rear ? ' 뒷모습' : ' 앞모습')}
    >
      {aura && <Picture source={pet.aura} full />}
      <Picture source={rear ? rearViews[species][stage] : pet[stage]} full />
    </figure>
  );
}
