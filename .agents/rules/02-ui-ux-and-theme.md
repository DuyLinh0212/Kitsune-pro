# UI, UX, Theme & Localization Rules

## 1. Theme Palette (Kitsune Warm Parchment & Vermilion)
Every web and mobile surface MUST follow the official Kitsune visual system derived from the approved design reference:
- **Canvas Background**: `#FFF8E8` with soft parchment gradient `linear-gradient(135deg, #FFFDF8 0%, #FFF8E8 58%, #F8EDCF 100%)`
- **Sidebar Surface**: `linear-gradient(180deg, #FFF4DF 0%, #FFE5BD 52%, #F8BC72 100%)` with border `rgba(210, 113, 47, 0.20)`
- **Card Surface**: `#FFFDF8` / `rgba(255, 253, 248, 0.92)` with delicate warm sand border `#EFDFBD` / `#EFD8A0`
- **Primary Brand Accent**: Vermilion-orange gradient `linear-gradient(135deg, #E8752B, #C9561F)` | Solid CTA `#D76024` | Hover `#B9471A`
- **Secondary Accent / Soft Apricot Tints**: `#FFE5CF`, `#FFF3DF`, `#F8E6D6`, `#F6DDC2`, `#F6B16F`
- **Typography Ink**: Primary `#302511` / `#43291B` | Secondary `#806E4C` / `#8C5E40` | Kicker/Eyebrow `#B45D27`
- **Semantic Status**: Success `#167843` (`#E8F8ED`) | Danger `#B42318` (`#FFF0EE`) | Warning `#B45D27` (`#FFF4DF`)

## 2. Typography Consistency
- Use one unified font stack across all web apps: `'Be Vietnam Pro', 'Noto Sans JP', system-ui, -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif`.
- Never mix unrelated display fonts or inconsistent font scales within the same view.

## 3. Balanced Responsive Layout & Density
- Every page MUST be responsive across desktop, tablet, and mobile viewports.
- Maintain balanced visual density: neither overcrowded with walls of widgets nor awkwardly empty.
- **STRICTLY FORBIDDEN**: Never generate generic page intro headers consisting of a tab-title heading plus a filler subtitle sentence underneath (for example, opening a "Cầu thủ" / "Từ vựng" tab and immediately rendering `<h1>Danh sách cầu thủ</h1><p>Quản lý và xem tất cả cầu thủ trong hệ thống...</p>`). The top bar / navigation context already establishes where the user is — go straight into functional controls, filters, and content.

## 4. Custom SVG Icons ONLY
- NEVER install or use default icon libraries (`lucide-react`, `react-icons`, `@heroicons/react`, `@expo/vector-icons`, Material Icons, or raw emojis as navigation/UI icons).
- Every icon MUST be a handcrafted, reusable custom SVG component stored under `shared/ui/icons/`.

## 5. Loading Fox Component
- Standard loading indicator across Web and Mobile is the `LoadingFox` component powered by `/lottie/happy-fox.json` (sourced from the original Kitsune reference component), supporting configurable `size` and localized `message` plus compact inline mode.

## 6. No Raw Code or Technical Data on UI
- Never render raw JSON blobs, enum internal keys, database table names, SQL errors, or stack traces directly in user-facing UI.
- Translate every enum value and state into friendly localized labels.

## 7. Synchronized Multilingual Support (i18n)
- Supported locales: Vietnamese (`vi`), English (`en`), Japanese (`ja`).
- Whenever ANY UI label, button, placeholder, empty state, filter, or notification is added or modified, update ALL three locale dictionaries (`vi`, `en`, `ja`) in the same task so no key drifts out of sync.
