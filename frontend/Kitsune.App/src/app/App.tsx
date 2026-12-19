import React, { useState } from 'react';
import { SafeAreaView, StyleSheet, Text, View } from 'react-native';
import { StatusBar } from 'expo-status-bar';
import { MobileLanguageBar } from '@/features/language-switcher/ui/MobileLanguageBar';
import {
  CommunityScreen,
  DictionaryScreen,
  HomeScreen,
  LearningScreen,
} from '@/pages/screens/MobileScreens';
import { MobileTabRoute } from '@/shared/config/enums';
import { KITSUNE_THEME } from '@/shared/config/theme';
import { MobileI18nProvider, useMobileI18n } from '@/shared/i18n/I18nContext';
import { BottomTabBar } from '@/widgets/bottom-tabs/ui/BottomTabBar';

function KitsuneMobileShell() {
  const { messages } = useMobileI18n();
  const [activeTab, setActiveTab] = useState<MobileTabRoute>(MobileTabRoute.Home);

  return (
    <SafeAreaView style={styles.root}>
      <StatusBar style="dark" />
      <View style={styles.header}>
        <Text style={styles.brand}>{messages.brandTitle}</Text>
        <MobileLanguageBar />
      </View>

      <View style={styles.body}>
        {activeTab === MobileTabRoute.Home ? <HomeScreen /> : null}
        {activeTab === MobileTabRoute.Dictionary ? <DictionaryScreen /> : null}
        {activeTab === MobileTabRoute.Learning ? <LearningScreen /> : null}
        {activeTab === MobileTabRoute.Community ? <CommunityScreen /> : null}
      </View>

      <BottomTabBar activeTab={activeTab} onSelectTab={setActiveTab} />
    </SafeAreaView>
  );
}

export function App() {
  return (
    <MobileI18nProvider>
      <KitsuneMobileShell />
    </MobileI18nProvider>
  );
}

const styles = StyleSheet.create({
  root: {
    flex: 1,
    backgroundColor: KITSUNE_THEME.colors.canvasBase,
  },
  header: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    paddingHorizontal: 16,
    paddingVertical: 12,
    borderBottomWidth: 1,
    borderBottomColor: KITSUNE_THEME.colors.borderWarm,
    backgroundColor: KITSUNE_THEME.colors.surfaceCard,
  },
  brand: {
    fontSize: 17,
    fontWeight: '800',
    letterSpacing: 1.2,
    color: KITSUNE_THEME.colors.inkSidebar,
  },
  body: {
    flex: 1,
  },
});
