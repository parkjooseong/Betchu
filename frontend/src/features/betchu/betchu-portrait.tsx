import { Image } from 'expo-image';
import { StyleSheet, View } from 'react-native';

import { characters, type GrowthStage, rearViews, type Species, stageLabels } from './characters';

type Props = {
  species: Species;
  growthStage: GrowthStage;
  showAura?: boolean;
  size: number;
  decorative?: boolean;
  rear?: boolean;
};

export function BetchuPortrait({ species, growthStage, showAura, size, decorative, rear }: Props) {
  const pet = characters[species];
  const aura = growthStage === 'FINAL' && showAura;
  const label = [pet.name, stageLabels[growthStage], aura && '숙련 오라', rear && '뒷모습']
    .filter(Boolean)
    .join(' ');

  return (
    <View
      style={{ width: size, height: size }}
      accessible={!decorative}
      accessibilityRole={decorative ? undefined : 'image'}
      accessibilityLabel={decorative ? undefined : label}
    >
      {aura && <Image source={pet.aura} style={StyleSheet.absoluteFill} contentFit="contain" />}
      <Image
        source={rear ? rearViews[species][growthStage] : pet[growthStage]}
        style={StyleSheet.absoluteFill}
        contentFit="contain"
      />
    </View>
  );
}
