# Kitsune Visual Design System & Theme Tokens

Derived directly from the approved Kitsune design reference (warm parchment study desk, soft apricot navigation rail, vermilion-orange action accents, and espresso typography).

## Color Palette

| Token | Hex / Value | Usage |
|-------|-------------|-------|
| `--canvas-base` | `#FFF8E8` | Base viewport canvas |
| `--canvas-gradient` | `linear-gradient(135deg, #FFFDF8 0%, #FFF8E8 58%, #F8EDCF 100%)` | Page main content background |
| `--sidebar-gradient` | `linear-gradient(180deg, #FFF4DF 0%, #FFE5BD 52%, #F8BC72 100%)` | Sidebar navigation shell |
| `--surface-card` | `#FFFDF8` | Card surfaces & modal containers |
| `--surface-warm` | `#FFFAF0` | Inner ring wells & highlighted panels |
| `--surface-tint` | `#FFE5CF` | Icon wells & badge tints |
| `--border-warm` | `#EFDFBD` | Standard card border |
| `--border-strong` | `#EFD8A0` | Hero card & active frame border |
| `--accent-primary` | `#D76024` | Primary button / CTA fill |
| `--accent-primary-hover` | `#B9471A` | Primary CTA hover fill |
| `--accent-gradient` | `linear-gradient(135deg, #E8752B, #C9561F)` | Active sidebar pill & primary highlight |
| `--accent-kicker` | `#B45D27` | Micro eyebrows & numeric highlights |
| `--ink-primary` | `#302511` | Primary headings & high-contrast copy |
| `--ink-sidebar` | `#43291B` | Sidebar brand & menu labels |
| `--ink-secondary` | `#806E4C` | Supporting descriptions & chart captions |
| `--ink-muted` | `#9C8861` | Axis ticks & subtle metadata |
| `--chart-track` | `#F8E6D6` | Weekly activity bar track |
| `--chart-bar` | `linear-gradient(180deg, #F6B16F, #E8752B)` | Regular day bar |
| `--chart-bar-today` | `linear-gradient(180deg, #F07853, #CF5936)` | Today activity bar |

## Typography
- Unified Font Stack: `'Be Vietnam Pro', 'Noto Sans JP', system-ui, -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif`

## Component Standards
- **Icons**: Handcrafted SVG components under `shared/ui/icons/` ONLY (zero third-party icon libraries).
- **Loading Indicator**: `LoadingFox` powered by `/lottie/happy-fox.json`.
- **Empty State**: Localized `"Chưa có dữ liệu"` / `"No data available"` / `"データがありません"` whenever an API returns zero records.
- **No Redundant Page Headings**: Never add a generic tab heading + subtitle banner inside page bodies; enter directly into filters, metrics, and actionable workspace panels.
