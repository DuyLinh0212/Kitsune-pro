import React from 'react';
import { StyleSheet, Text, View } from 'react-native';
import { KITSUNE_THEME } from '../config/theme';
import { useMobileI18n } from '../i18n/I18nContext';
import { EmptyTraySvg } from './icons/MobileIcons';

export function EmptyState() {
  const { messages } = useMobileI18n();
  return (
    <View style={styles.box}>
      <EmptyTraySvg color={KITSUNE_THEME.colors.accentKicker} size={32} />
      <Text style={styles.text}>{messages.emptyData}</Text>
    </View>
  );
}

const styles = StyleSheet.create({
  box: {
    alignItems: 'center',
    justifyContent: 'center',
    gap: 10,
    padding: 32,
    borderRadius: KITSUNE_THEME.radius.card,
    borderWidth: 1,
    borderStyle: 'dashed',
    borderColor: KITSUNE_THEME.colors.borderStrong,
    backgroundColor: KITSUNE_THEME.colors.surfaceCard,
  },
  text: {
    fontSize: 15,
    fontWeight: '700',
    color: KITSUNE_THEME.colors.inkSecondary,
  },
});
