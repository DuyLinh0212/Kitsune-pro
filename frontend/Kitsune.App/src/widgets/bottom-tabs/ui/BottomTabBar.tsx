import React from 'react';
import { Pressable, StyleSheet, Text, View } from 'react-native';
import { MobileTabRoute } from '@/shared/config/enums';
import { KITSUNE_THEME } from '@/shared/config/theme';
import { useMobileI18n } from '@/shared/i18n/I18nContext';
import {
  CommunityBubbleSvg,
  DictionaryBookSvg,
  HomeToriiSvg,
  LearningCapSvg,
} from '@/shared/ui/icons/MobileIcons';

interface BottomTabBarProps {
  activeTab: MobileTabRoute;
  onSelectTab: (next: MobileTabRoute) => void;
}

export function BottomTabBar({ activeTab, onSelectTab }: BottomTabBarProps) {
  const { messages } = useMobileI18n();

  const items: Array<{ key: MobileTabRoute; label: string; renderIcon: (color: string) => React.ReactNode }> = [
    { key: MobileTabRoute.Home, label: messages.tabOverview, renderIcon: (color) => <HomeToriiSvg color={color} /> },
    { key: MobileTabRoute.Dictionary, label: messages.tabDictionary, renderIcon: (color) => <DictionaryBookSvg color={color} /> },
    { key: MobileTabRoute.Learning, label: messages.tabLearning, renderIcon: (color) => <LearningCapSvg color={color} /> },
    { key: MobileTabRoute.Community, label: messages.tabCommunity, renderIcon: (color) => <CommunityBubbleSvg color={color} /> },
  ];

  return (
    <View style={styles.bar}>
      {items.map((item) => {
        const isActive = item.key === activeTab;
        const color = isActive ? KITSUNE_THEME.colors.accentPrimary : KITSUNE_THEME.colors.inkSecondary;
        return (
          <Pressable key={item.key} style={styles.tab} onPress={() => onSelectTab(item.key)}>
            {item.renderIcon(color)}
            <Text style={[styles.label, { color }]}>{item.label}</Text>
          </Pressable>
        );
      })}
    </View>
  );
}

const styles = StyleSheet.create({
  bar: {
    flexDirection: 'row',
    borderTopWidth: 1,
    borderTopColor: KITSUNE_THEME.colors.borderWarm,
    backgroundColor: KITSUNE_THEME.colors.surfaceCard,
    paddingVertical: 10,
    paddingHorizontal: 8,
  },
  tab: {
    flex: 1,
    alignItems: 'center',
    gap: 4,
  },
  label: {
    fontSize: 11,
    fontWeight: '700',
  },
});
