import React from 'react';
import { StyleSheet, Text, View } from 'react-native';
import LottieView from 'lottie-react-native';
import { KITSUNE_THEME } from '../config/theme';
import { useMobileI18n } from '../i18n/I18nContext';
import happyFoxAnimation from '../../../assets/lottie/happy-fox.json';

interface LoadingFoxProps {
  message?: string;
  size?: number;
}

export function LoadingFox({ message, size = 128 }: LoadingFoxProps) {
  const { messages } = useMobileI18n();
  const displayMessage = message === undefined ? messages.loadingDefault : message;

  return (
    <View style={styles.container}>
      <LottieView source={happyFoxAnimation} autoPlay loop style={{ width: size, height: size }} />
      {displayMessage ? <Text style={styles.message}>{displayMessage}</Text> : null}
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    alignItems: 'center',
    justifyContent: 'center',
    padding: 24,
    gap: 10,
  },
  message: {
    fontSize: 14,
    fontWeight: '600',
    color: KITSUNE_THEME.colors.inkSecondary,
  },
});
