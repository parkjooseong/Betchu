import { Image } from 'expo-image';
import { Link } from 'expo-router';
import { useState } from 'react';
import { Pressable, ScrollView, StyleSheet, Text, useWindowDimensions, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';

import { BetchuPortrait } from '@/features/betchu/betchu-portrait';
import { characters, type Species, speciesCodes, stageLabels } from '@/features/betchu/characters';
import { steps } from '@/features/betchu/growth';
import { characterPalettes, colors, radius, spacing, typography } from '@/theme/tokens';

export default function CharacterGallery() {
  const [species, setSpecies] = useState<Species>('STARLIGHT');
  const [rear, setRear] = useState(false);
  const [step, setStep] = useState<(typeof steps)[number]>(steps[1]);
  const { width, height } = useWindowDimensions();
  const size = Math.round(Math.min(width - 2 * spacing.md, Math.max(226, height * 0.37), 336));
  const pet = characters[species];
  const { sky, halo, ink } = characterPalettes[species];
  const mastered = 'showAura' in step && step.showAura;

  return (
    <SafeAreaView style={[styles.page, { backgroundColor: sky }]}>
      <ScrollView contentContainerStyle={styles.content}>
        <View style={styles.header}>
          <Link href="/" dismissTo asChild>
            <Pressable accessibilityLabel="홈으로 돌아가기" style={styles.back}>
              <View style={[styles.chevron, { borderColor: ink }]} />
            </Pressable>
          </Link>
          <Text accessibilityRole="header" style={styles.title}>
            배츄 도감
          </Text>
          <Pressable accessibilityRole="button" onPress={() => setRear(!rear)} style={styles.turn}>
            <Text style={[styles.label, { color: ink }]}>
              {rear ? '앞모습 보기' : '뒷모습 보기'}
            </Text>
          </Pressable>
        </View>
        <View style={styles.row}>
          {speciesCodes.map((code) => {
            const selected = species === code;
            return (
              <Pressable
                key={code}
                accessibilityRole="button"
                accessibilityLabel={characters[code].name}
                accessibilityState={{ selected }}
                onPress={() => setSpecies(code)}
                style={[styles.tile, { borderColor: selected ? ink : colors.surface }]}
              >
                <BetchuPortrait species={code} growthStage="BABY" size={52} decorative />
                <Text
                  numberOfLines={1}
                  adjustsFontSizeToFit
                  style={[styles.label, { color: selected ? ink : colors.textSecondary }]}
                >
                  {characters[code].name}
                </Text>
              </Pressable>
            );
          })}
        </View>
        <View style={styles.stage}>
          <View style={[styles.halo, { width: size * 0.91, backgroundColor: halo }]} />
          <BetchuPortrait
            species={species}
            growthStage={step.stage}
            rear={rear}
            showAura={mastered}
            size={size}
          />
        </View>
        <View style={styles.identity} accessibilityLiveRegion="polite">
          <Text style={[styles.stageName, { color: ink }]}>
            {mastered ? '숙련' : stageLabels[step.stage]}
          </Text>
          <Text style={styles.name}>{pet.name}</Text>
          {mastered ? (
            <View style={styles.reward}>
              <Image source={pet.badge} style={styles.badge} contentFit="contain" />
              <Text style={[styles.label, { color: ink }]}>{pet.title}</Text>
            </View>
          ) : (
            <Text style={styles.description}>
              {step.stage === 'EGG' ? pet.egg : pet.description}
            </Text>
          )}
        </View>
        <View style={styles.panel}>
          <Text style={styles.label}>인정받은 횟수</Text>
          <View style={styles.row}>
            {steps.map((item) => {
              const selected = step === item;
              const color = selected ? colors.surface : colors.textSecondary;
              return (
                <Pressable
                  key={item.label}
                  accessibilityRole="button"
                  accessibilityLabel={item.label + ' · ' + item.caption}
                  accessibilityState={{ selected }}
                  onPress={() => setStep(item)}
                  style={[styles.step, { backgroundColor: selected ? ink : sky }]}
                >
                  <Text style={[styles.label, { color }]}>{item.label}</Text>
                  <Text style={[styles.caption, { color }]}>{item.caption}</Text>
                </Pressable>
              );
            })}
          </View>
        </View>
      </ScrollView>
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  page: { flex: 1 },
  content: {
    width: '100%',
    maxWidth: 520,
    alignSelf: 'center',
    flexGrow: 1,
    padding: spacing.md,
    paddingBottom: spacing.xl,
    gap: spacing.md,
  },
  header: { minHeight: 48, alignItems: 'center', justifyContent: 'center' },
  turn: {
    position: 'absolute',
    right: 0,
    paddingHorizontal: spacing.sm,
    borderRadius: radius.pill,
    backgroundColor: colors.surface,
    minHeight: 44,
    justifyContent: 'center',
  },
  back: {
    position: 'absolute',
    left: 0,
    width: 44,
    height: 44,
    borderRadius: radius.pill,
    backgroundColor: colors.surface,
    alignItems: 'center',
    justifyContent: 'center',
  },
  chevron: {
    width: 11,
    height: 11,
    borderLeftWidth: 2,
    borderBottomWidth: 2,
    marginLeft: spacing.xs,
    transform: [{ rotate: '45deg' }],
  },
  title: { ...typography.title, color: colors.text, fontWeight: '800' },
  row: { flexDirection: 'row', gap: spacing.sm },
  tile: {
    flex: 1,
    alignItems: 'center',
    paddingTop: spacing.xs,
    paddingBottom: spacing.sm,
    borderWidth: 2,
    borderRadius: radius.lg,
    backgroundColor: colors.surface,
  },
  stage: { alignItems: 'center', justifyContent: 'center', flexGrow: 1 },
  halo: { position: 'absolute', aspectRatio: 1, borderRadius: radius.pill },
  identity: { alignItems: 'center', gap: spacing.xs },
  stageName: { ...typography.caption, fontWeight: '800' },
  name: { ...typography.display, color: colors.text, fontWeight: '900' },
  description: {
    ...typography.caption,
    color: colors.textSecondary,
    textAlign: 'center',
    lineHeight: 32,
  },
  panel: {
    backgroundColor: colors.surface,
    borderRadius: radius.lg,
    padding: spacing.md,
    gap: spacing.md,
  },
  step: {
    flex: 1,
    alignItems: 'center',
    justifyContent: 'center',
    gap: spacing.xs,
    paddingVertical: spacing.sm,
    borderRadius: radius.md,
  },
  label: { ...typography.caption, fontWeight: '700', color: colors.text, textAlign: 'center' },
  caption: { fontSize: 12, lineHeight: 18, textAlign: 'center' },
  reward: { flexDirection: 'row', alignItems: 'center', gap: spacing.xs },
  badge: { width: 32, height: 32 },
});
