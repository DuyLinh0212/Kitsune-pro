import React from 'react';
import Svg, { Path, Circle, Rect } from 'react-native-svg';

interface MobileIconProps {
  color: string;
  size?: number;
}

export function HomeToriiSvg({ color, size = 20 }: MobileIconProps) {
  return (
    <Svg width={size} height={size} viewBox="0 0 24 24" fill="none">
      <Path d="M3 6.5C7 5 17 5 21 6.5" stroke={color} strokeWidth={2} strokeLinecap="round" />
      <Path d="M5 10.5H19" stroke={color} strokeWidth={1.8} strokeLinecap="round" />
      <Path d="M7.5 6.5V20M16.5 6.5V20M12 6.5V10.5" stroke={color} strokeWidth={1.9} strokeLinecap="round" />
    </Svg>
  );
}

export function DictionaryBookSvg({ color, size = 20 }: MobileIconProps) {
  return (
    <Svg width={size} height={size} viewBox="0 0 24 24" fill="none">
      <Path
        d="M5 4.5H17.5C18.6 4.5 19.5 5.4 19.5 6.5V19.5H6.8C5.8 19.5 5 18.7 5 17.7V4.5Z"
        stroke={color}
        strokeWidth={1.8}
        strokeLinejoin="round"
      />
      <Path d="M8.5 9H15.5M5 17C5 15.9 5.9 15 7 15H19.5" stroke={color} strokeWidth={1.7} strokeLinecap="round" />
    </Svg>
  );
}

export function LearningCapSvg({ color, size = 20 }: MobileIconProps) {
  return (
    <Svg width={size} height={size} viewBox="0 0 24 24" fill="none">
      <Path d="M4 7.5L12 4L20 7.5L12 11L4 7.5Z" stroke={color} strokeWidth={1.8} strokeLinejoin="round" />
      <Path d="M7 9.5V15.3C7 16.8 9.2 18.2 12 18.2C14.8 18.2 17 16.8 17 15.3V9.5" stroke={color} strokeWidth={1.8} strokeLinecap="round" />
    </Svg>
  );
}

export function CommunityBubbleSvg({ color, size = 20 }: MobileIconProps) {
  return (
    <Svg width={size} height={size} viewBox="0 0 24 24" fill="none">
      <Path
        d="M5 6.5C5 5.4 5.9 4.5 7 4.5H17C18.1 4.5 19 5.4 19 6.5V14C19 15.1 18.1 16 17 16H11L7 19.5V16H7C5.9 16 5 15.1 5 14V6.5Z"
        stroke={color}
        strokeWidth={1.8}
        strokeLinejoin="round"
      />
    </Svg>
  );
}

export function SearchLensSvg({ color, size = 18 }: MobileIconProps) {
  return (
    <Svg width={size} height={size} viewBox="0 0 24 24" fill="none">
      <Circle cx={11} cy={11} r={6.5} stroke={color} strokeWidth={1.9} />
      <Path d="M16 16L20 20" stroke={color} strokeWidth={1.9} strokeLinecap="round" />
    </Svg>
  );
}

export function EmptyTraySvg({ color, size = 32 }: MobileIconProps) {
  return (
    <Svg width={size} height={size} viewBox="0 0 36 36" fill="none">
      <Rect x={5} y={8} width={26} height={20} rx={6} stroke={color} strokeWidth={2} />
      <Path d="M5 20H13L15.2 23H20.8L23 20H31" stroke={color} strokeWidth={2} strokeLinecap="round" strokeLinejoin="round" />
    </Svg>
  );
}
