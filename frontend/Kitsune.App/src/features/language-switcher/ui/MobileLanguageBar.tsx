import React from 'react';
import { Pressable, StyleSheet, Text, View } from 'react-native';
import { SupportedLocale } from '@/shared/config/enums';
import { KITSUNE_THEME } from '@/shared/config/theme';
import { useMobileI18n } from '@/shared/i18n/I18nContext';

const LOCALES: Array<{ code: SupportedLocale; label: string }> = [
  { code: SupportedLocale.Vietnamese, label: 'VI' },
  { code: SupportedLocale.English, label: 'EN' },
  { code: SupportedLocale.Japanese, label: 'JA' },
];

export function MobileLanguageBar() {
  const { locale, changeLocale } = useMobileI18n();

  return (
    <View style={styles.row}>
      {LOCALES.map((item) => {
        const active = item.code === locale;
        return (
          <Pressable
            key={item.code}
            style={[styles.pill, active && styles.pillActive]}
            onPress={() => changeLocale(item.code)}
          >
            <Text style={[styles.label, active && styles.labelActive]}>{item.label}</Text>
          </Pressable>
        );
      })}
    </View>
  );
}

const styles = StyleSheet.create({
  row: {
    flexDirection: 'row',
    gap: 6,
  },
  pill: {
    paddingHorizontal: 10,
    paddingVertical: 5,
    borderRadius: KITSUNE_THEME.radius.pill,
    borderWidth: 1,
    borderColor: KITSUNE_THEME.colors.borderWarm,
    backgroundColor: KITSUNE_THEME.colors.surfaceCard,
  },
  pillActive: {
    backgroundColor: KITSUNE_THEME.colors.accentPrimary,
    borderColor: KITSUNE_THEME.colors.accentPrimary,
  },
  label: {
    fontSize: 11,
    fontWeight: '700',
    color: KITSUNE_THEME.colors.inkSidebar,
  },
  labelActive: {
    color: '#FFFDF8',
  },
});
