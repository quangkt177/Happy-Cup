---
version: alpha
name: Order
description: |
  Highlands Coffee's design system embodies warm, approachable craftsmanship
  rooted in Vietnamese heritage and coffee tradition. The visual language blends
  rich earth tones with vibrant accent colors, creating an inviting, energetic
  experience that celebrates both the product and community. The palette and
  typography emphasize clarity and accessibility, with generous whitespace
  allowing product imagery and promotional content to breathe. Rounded,
  pill-shaped interactive elements and soft shadows contribute to a modern,
  friendly atmosphere that feels contemporary yet grounded in the brand's 1999
  origins.
source:
  url: "https://order.highlandscoffee.com.vn/"
  pagesAnalyzed: 1
  extractedAt: 2026-10-30
  tokensMeasured: true
colors:
  primary: "#0071FE"
  accent: "#FF7272"
  canvas: "#000000"
  surface: "#FFFFFF"
  on-primary: "#000000"
  hairline: "#EBEBEB"
  info: "#2E72D2"
  accent-1: "#B22A2E"
  neutral-1: "#F9F9F6"
  neutral-2: "#E1E1E1"
typography:
  heading-lg:
    fontFamily: Roboto
    fontSize: 22.4px
    fontWeight: 500
    lineHeight: 1.2
    letterSpacing: 0px
  heading-md:
    fontFamily: Roboto
    fontSize: 18px
    fontWeight: 500
    lineHeight: 1.2
    letterSpacing: 0px
  heading-sm:
    fontFamily: Roboto
    fontSize: 16px
    fontWeight: 400
    lineHeight: 1.38
    letterSpacing: 0px
  heading-xs:
    fontFamily: Roboto
    fontSize: 15px
    fontWeight: 700
    lineHeight: 1.2
    letterSpacing: 0px
  body-lg:
    fontFamily: Roboto
    fontSize: 16px
    fontWeight: 400
    lineHeight: 1.5
    letterSpacing: 0px
  body-lg-strong:
    fontFamily: Roboto
    fontSize: 16px
    fontWeight: 500
    lineHeight: 1.5
    letterSpacing: 0px
  body-lg-tight:
    fontFamily: Roboto
    fontSize: 16px
    fontWeight: 500
    lineHeight: 1.25
    letterSpacing: 0px
  body-md:
    fontFamily: Roboto
    fontSize: 15px
    fontWeight: 400
    lineHeight: 1.5
    letterSpacing: 0px
  body-sm:
    fontFamily: Roboto
    fontSize: 14px
    fontWeight: 700
    lineHeight: 1.5
    letterSpacing: 0px
  body-xs:
    fontFamily: Roboto
    fontSize: 13px
    fontWeight: 400
    lineHeight: 1.2
    letterSpacing: 0px
  button-md:
    fontFamily: Roboto
    fontSize: 16px
    fontWeight: 400
    lineHeight: 1
    letterSpacing: 0px
  button-sm:
    fontFamily: Roboto
    fontSize: 14px
    fontWeight: 400
    lineHeight: 1.5
    letterSpacing: 0px
  button-xs:
    fontFamily: Roboto
    fontSize: 12px
    fontWeight: 400
    lineHeight: 2
    letterSpacing: 0px
  caption-md:
    fontFamily: Roboto
    fontSize: 12px
    fontWeight: 400
    lineHeight: 1.5
    letterSpacing: 0px
  caption-md-uppercase:
    fontFamily: Roboto
    fontSize: 12px
    fontWeight: 400
    letterSpacing: 1.4px
    textTransform: uppercase
  caption-md-strong:
    fontFamily: Roboto
    fontSize: 12px
    fontWeight: 700
    lineHeight: 1.5
    letterSpacing: 0px
  caption-sm:
    fontFamily: Roboto
    fontSize: 11.2px
    fontWeight: 400
    lineHeight: 1.5
    letterSpacing: 0px
  caption-xs:
    fontFamily: Roboto
    fontSize: 9px
    fontWeight: 400
    lineHeight: 1.4
    letterSpacing: 0px
rounded:
  none: 0px
  xs: 3px
  sm: 4px
  md: 8px
  full: 9999px
spacing:
  xxs: 4px
  xs: 8px
  sm: 12px
  md: 16px
  lg: 24px
  xl: 36px
  xxl: 60px
borderWidths:
  thin: 1px
shadows:
  sm: "rgba(0, 0, 0, 0.4) 0px 0px 5px 1px"
  md: "rgba(0, 0, 0, 0.25) 0px 0px 5px 0px"
elevationStrategy: layered-micro
themes:
  derived: light   # the other theme is the site's measured palette
  light:
    bg: "#F7FBFF"
    surface: "#EDF1F5"
    surfaceRaised: "#E6E9ED"
    text: "#10161D"
    textMuted: "#676C71"
    border: "#D4D8DB"
    accent: "#0068EA"
    accentFg: "#FFFFFF"
    focusRing: "#0071FE"
    elevation: shadow
  dark:
    bg: "#000000"
    surface: "#FFFFFF"
    surfaceRaised: "#FFFFFF"
    text: "#111111"
    textMuted: "#0B0B0B"
    border: "#EBEBEB"
    accent: "#0071FE"
    accentFg: "#000000"
    focusRing: "#0071FE"
    elevation: "border+surface"
  contrastFailures:
    - "dark: text on bg = 1.11:1 (needs 4.5:1)"
    - "dark: muted on bg = 1.07:1 (needs 4.5:1)"
components:
  button-filled:
    border: "1px solid {colors.hairline}"
    height: 44px
    fontSize: 0px
    fontFamily: Roboto
    fontWeight: 400
    lineHeight: 44px
    rounded: "100%"
    backgroundColor: "{colors.hairline}"
  button-filled-sm:
    typography: "{typography.button-sm}"
    textColor: "{colors.surface}"
    height: 28px
    padding: "2px 15px 2px 15px"
    rounded: 99999px
    backgroundColor: "rgb(187, 39, 49)"
  button-icon:
    textColor: "{colors.surface}"
    height: 30px
    padding: "4px 4px 4px 4px"
    fontSize: 18px
    boxShadow: "rgba(0, 0, 0, 0.25) -2px 2px 6px 0px"
    fontFamily: Roboto
    fontWeight: 400
    lineHeight: 1.5
    rounded: "100%"
    backgroundColor: "{colors.accent}"
  button-icon-2:
    typography: "{typography.body-lg}"
    textColor: "{colors.surface}"
    height: 30px
    padding: "4px 4px 4px 4px"
    boxShadow: "rgba(0, 0, 0, 0.25) -2px 2px 6px 0px"
    rounded: "100%"
    backgroundColor: "{colors.accent}"
  button-outline:
    typography: "{typography.button-sm}"
    textColor: "{colors.on-primary}"
    border: "2px solid {colors.accent-1}"
    height: 45px
    padding: "8px 8px 8px 8px"
    rounded: 6px
  card:
    typography: "{typography.body-lg}"
    textColor: "{colors.on-primary}"
    padding: "0px 15px 0px 15px"
    rounded: "{rounded.md}"
    backgroundColor: "{colors.surface}"
  badge-text:
    typography: "{typography.body-lg}"
    textColor: "{colors.on-primary}"
    height: 42px
  badge-text-sm:
    typography: "{typography.body-lg-tight}"
    textColor: "rgb(175, 39, 46)"
    height: 20px
    rounded: "{rounded.xs}"
  footer:
    typography: "{typography.body-lg}"
    textColor: "{colors.on-primary}"
    backgroundColor: "{colors.surface}"
  link:
    typography: "{typography.body-md}"
    textColor: "{colors.on-primary}"
  link-sm:
    typography: "{typography.body-lg}"
    textColor: "{colors.primary}"
    border: "1px solid {colors.primary}"
    padding: "7px 20px 7px 20px"
    rounded: 99999px
states:
  other-focus:
    target: other
    state: focus
    outline: none
  button-hover:
    target: button
    state: hover
    boxShadow: none
    borderColor: currentcolor
    borderWidth: medium
  other-hover:
    target: other
    state: hover
    textColor: "{colors.surface}"
  button-active:
    target: button
    state: active
    transform: "scale(0.98)"
  other-active:
    target: other
    state: active
    backgroundColor: "rgb(247, 247, 247)"
  other-disabled:
    target: other
    state: disabled
    opacity: 0.4
  link-hover:
    target: link
    state: hover
    textColor: "rgb(0, 91, 211)"
    textDecoration: underline
  input-focus:
    target: input
    state: focus
    outline: none
  input-disabled:
    target: input
    state: disabled
    textColor: "rgb(153, 153, 153)"
    backgroundColor: "{colors.surface}"
  other-focus-visible:
    target: other
    state: focus-visible
    outline: none
    boxShadow: none
  button-disabled:
    target: button
    state: disabled
    opacity: 0.5
breakpoints:
  - width: 375
    containerWidth: 1920
    gridColumns: 0
    navLinksVisible: 11
    menuToggleVisible: false
    headingPx: 22
    bodyPx: 16
    sectionPaddingX: 10
  - width: 768
    containerWidth: 1920
    gridColumns: 0
    navLinksVisible: 11
    menuToggleVisible: false
    headingPx: 22
    bodyPx: 16
    sectionPaddingX: 10
  - width: 1024
    containerWidth: 1920
    gridColumns: 1
    navLinksVisible: 11
    menuToggleVisible: false
    headingPx: 22
    bodyPx: 16
    sectionPaddingX: 10
  - width: 1280
    containerWidth: 1920
    gridColumns: 3
    navLinksVisible: 22
    menuToggleVisible: false
    headingPx: 22
    bodyPx: 16
    sectionPaddingX: 10
  - width: 1440
    containerWidth: 1920
    gridColumns: 3
    navLinksVisible: 22
    menuToggleVisible: false
    headingPx: 22
    bodyPx: 16
    sectionPaddingX: 10
coverage:
  statesFound: 61
  gradientsFound: 0
  rolesUnassigned: 3
  archetypesUnnamed: 0
  archetypesDetected: 0
  responsiveMeasured: true
  stylesheetsBlocked: true
  semanticRampDeclared: true
---

# Design System Inspired by Highlands Coffee

## 1. Visual Theme & Atmosphere

Highlands Coffee's design system embodies warm, approachable craftsmanship rooted in Vietnamese heritage and coffee tradition. The visual language blends rich earth tones with vibrant accent colors, creating an inviting, energetic experience that celebrates both the product and community. The palette and typography emphasize clarity and accessibility, with generous whitespace allowing product imagery and promotional content to breathe. Rounded, pill-shaped interactive elements and soft shadows contribute to a modern, friendly atmosphere that feels contemporary yet grounded in the brand's 1999 origins.

**Key Characteristics**
- Warm, heritage-inspired color blocking with sharp brand blues and reds
- Pill-shaped buttons and form inputs for modern, approachable interaction
- Generous vertical spacing and modular grid layout
- Typography-driven hierarchy with strong weight contrast (400 to 700)
- Product-centric layout with photography as primary visual anchor
- Vietnamese language support with clear, consistent labeling

## 2. Color Palette & Roles

### Primary
- **Brand Accent** (`{colors.primary}` — `#0071FE`): Primary call-to-action buttons, link text, active states, and brand accent elements. Used for critical interactive surfaces and navigation highlights.

### Accent Colors
- **Secondary Accent** (`{colors.accent}` — `#FF7272`): Hero promotional bands, secondary icon buttons, and accent graphic elements. Energetic and warmth-focused.
- **Decorative Accent** (`{colors.accent-1}` — `#B22A2E`): Decorative color with no measured semantic role. Used in badge text and subtle brand reinforcement contexts.

### Interactive
- **Info State** (`{colors.info}` — `#2E72D2`): Informational messaging and supporting interactive states.

### Neutral Scale
- **Canvas / On Primary** (`{colors.canvas}` — `#000000`): Default page background and label color on primary surfaces.
- **Surface** (`{colors.surface}` — `#FFFFFF`): Card and panel backgrounds, primary content surface.
- **Hairline** (`{colors.hairline}` — `#EBEBEB`): 1px borders, dividers, and subtle visual separation.
- **Neutral (Light)** (`{colors.neutral-1}` — `#F9F9F6`): Light background tint, subtle surface variation.
- **Neutral (Medium)** (`{colors.neutral-2}` — `#E1E1E1`): Medium-tone neutral for borders and secondary separators.

## 3. Typography Rules

### Font Family
- **Primary**: Roboto (https://fonts.googleapis.com/) with fallback stack: `Roboto, -apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif`
- **Secondary**: Roboto (monospace fallback not required; system uses Roboto throughout)

### Hierarchy

| Role | Font | Size | Weight | Line Height | Letter Spacing | Notes |
|---|---|---|---|---|---|---|
| Display Large | Roboto | 22.4px | 500 | 1.2 | 0px | Hero headings, h2 elements |
| Heading Large | Roboto | 18px | 500 | 1.2 | 0px | Section titles, h4 elements |
| Heading Medium | Roboto | 16px | 400 | 1.38 | 0px | Subsection heads, h3 elements |
| Heading Small | Roboto | 15px | 700 | 1.2 | 0px | Prominent labels and accents |
| Body Large | Roboto | 16px | 400 | 1.5 | 0px | Default body copy and list items |
| Body Large Strong | Roboto | 16px | 500 | 1.5 | 0px | Emphasized body text |
| Body Large Tight | Roboto | 16px | 500 | 1.25 | 0px | Dense body copy with reduced line height |
| Body Medium | Roboto | 15px | 400 | 1.5 | 0px | Primary body text, standard paragraph |
| Body Small | Roboto | 14px | 700 | 1.5 | 0px | Strong secondary text |
| Body Extra Small | Roboto | 13px | 400 | 1.2 | 0px | Tertiary text, compact contexts |
| Button Medium | Roboto | 16px | 400 | 1 | 0px | Large button labels |
| Button Small | Roboto | 14px | 400 | 1.5 | 0px | Default button text |
| Button Extra Small | Roboto | 12px | 400 | 2 | 0px | Compact button labels |
| Caption Medium | Roboto | 12px | 400 | 1.5 | 0px | Standard captions and helper text |
| Caption Medium Strong | Roboto | 12px | 700 | 1.5 | 0px | Emphasized captions |
| Caption Medium Uppercase | Roboto | 12px | 400 | 1.5 | 1.4px | Uppercase labels with tracking, all-caps headings |
| Caption Small | Roboto | 11.2px | 400 | 1.5 | 0px | Micro captions and fine print |
| Caption Extra Small | Roboto | 9px | 400 | 1.4 | 0px | Smallest supported caption size |

### Principles
- **Weight contrast drives hierarchy**: Body is 400, headings and emphasis are 500–700. Use weight before size to signal importance.
- **Line height supports readability**: Body text uses 1.5 for comfortable reading; headings compress to 1.2 for visual impact.
- **Letter spacing reserved for emphasis**: Only caption-md-uppercase applies tracking (`1.4px`) to signal special status (brand labels, all-caps headings).
- **Pixel-perfect sizes**: All measurements are exact; do not round or estimate intermediate sizes.
- **Fallback stack includes system fonts** for performance and reliability across platforms.

## 4. Component Stylings

### Buttons

#### Primary / Filled Small Button
- **Background**: `#BB2731` (RGB `187, 39, 49`)
- **Text Color**: `#FFFFFF`
- **Padding**: `2px 15px 2px 15px`
- **Border Radius**: `{rounded.full}` (9999px, pill shape)
- **Border**: none
- **Font**: `{typography.button-sm}` (14px, weight 400, line-height 1.5)
- **Width**: 101px
- **Height**: 28px
- **Box Shadow**: none
- **Hover State**: backgroundColor `#052A45`, color `#FFFFFF`, borderColor `#000000`

#### Icon Button
- **Background**: `#FF7272`
- **Icon Color**: `#FFFFFF`
- **Padding**: `4px 4px 4px 4px`
- **Border Radius**: `{rounded.full}` (100%, circular)
- **Border**: `1px solid transparent`
- **Width**: 30px
- **Height**: 30px
- **Font Size**: 18px
- **Box Shadow**: `rgba(0, 0, 0, 0.25) -2px 2px 6px 0px`
- **Hover State**: transform scale(1.1), opacity 0.9

#### Icon Button (Variant 2)
- **Background**: `#FF7272`
- **Icon Color**: `#FFFFFF`
- **Padding**: `4px 4px 4px 4px`
- **Border Radius**: `{rounded.full}` (100%, circular)
- **Border**: `1px solid transparent`
- **Width**: 30px
- **Height**: 30px
- **Font Size**: 16px
- **Box Shadow**: `rgba(0, 0, 0, 0.25) -2px 2px 6px 0px`

#### Outline Button
- **Background**: transparent
- **Text Color**: `#000000`
- **Padding**: `8px 8px 8px 8px`
- **Border**: `2px solid #B22A2E`
- **Border Radius**: `{rounded.sm}` (4px, subtle corner)
- **Font**: `{typography.button-sm}` (14px, weight 400)
- **Width**: 136px
- **Height**: 45px
- **Hover State**: color `var(--buttonColor)`, transform scaleX(0)

#### Filled Icon Button (Small)
- **Background**: `#EBEBEB`
- **Border**: `1px solid #EBEBEB`
- **Border Radius**: `{rounded.full}` (100%)
- **Width**: 44px
- **Height**: 44px
- **Padding**: `0px 0px 0px 0px`
- **Font Size**: 0px (icon-only)
- **Line Height**: 44px
- **Hover State**: opacity 1, borderColor currentcolor

#### Active State
- **transform**: scale(0.98)

### Cards & Containers

#### Default Card
- **Background**: `#FFFFFF`
- **Text Color**: `#000000`
- **Padding**: `0px 15px 0px 15px`
- **Border Radius**: `{rounded.md}` (8px)
- **Border**: none
- **Font**: `{typography.body-lg}` (16px, weight 400, line-height 1.5)
- **Box Shadow**: none
- **Width**: 1440px (responsive container)
- **Height**: 139px
- **Use**: Product cards, promotional sections, content panels

### Inputs & Forms

#### Form Input (Pill-shaped)
- **Background**: `#FFFFFF`
- **Text Color**: `#000000`
- **Border Radius**: `{rounded.full}` (pill shape, 9999px)
- **Border**: `1px solid {colors.hairline}` (`#EBEBEB`)
- **Padding**: varies by input type
- **Font**: `{typography.body-md}` (15px, weight 400)
- **Focus State**: borderColor `var(--textPriceNew)`, outline none
- **Hover State**: borderColor `var(--textPriceNew)`
- **Disabled State**: color `#999999`, backgroundColor `#FFFFFF`, opacity 0.5

### Navigation

#### Navigation Bar
- **Background**: `#BB2731` (accent red, brand header)
- **Text Color**: `#FFFFFF` (labels on primary)
- **Box Shadow**: `rgba(0, 0, 0, 0.4) 0px 0px 5px 1px` (sm elevation)
- **Padding**: `{spacing.md}` (16px) vertical, `{spacing.md}` (16px) horizontal
- **Navigation Links Visible**: 11 links at mobile (375px), 22 links at desktop (1280px+)
- **Font**: `{typography.body-md}` (15px) for link text
- **Hover State**: color `#FFFFFF`, backgroundColor `rgba(0, 0, 0, 0.15)`

#### Navigation Link
- **Default Color**: `#FFFFFF`
- **Hover Color**: underline, color maintained
- **Active State**: color `var(--buttonColorBundle, #005BD3)` (info blue)

### Badges

#### Badge Text
- **Background**: transparent
- **Text Color**: `#000000`
- **Border Radius**: `{rounded.none}` (0px, sharp)
- **Border**: none
- **Font**: `{typography.body-lg}` (16px, weight 400, line-height 1.5)
- **Padding**: `0px 0px 0px 0px`
- **Width**: 158px
- **Height**: 42px

#### Badge Text Small
- **Background**: transparent
- **Text Color**: `#AF272E`
- **Border Radius**: `{rounded.xs}` (3px)
- **Border**: none
- **Font**: `{typography.heading-md}` (16px, weight 500)
- **Padding**: `0px 0px 0px 0px`
- **Width**: 18px
- **Height**: 20px

### Links

#### Link Default
- **Text Color**: `#000000`
- **Background**: transparent
- **Border Radius**: `{rounded.none}` (0px)
- **Border**: none
- **Font**: `{typography.body-md}` (15px, weight 400, line-height 1.5)
- **Padding**: `0px 0px 0px 0px`
- **Hover State**: color `#005BD3`, textDecoration underline

#### Link Small (Outlined)
- **Text Color**: `{colors.primary}` (`#0071FE`)
- **Border**: `1px solid {colors.primary}` (`#0071FE`)
- **Border Radius**: `{rounded.full}` (pill)
- **Background**: transparent
- **Padding**: `7px 20px 7px 20px`
- **Font**: `{typography.body-lg}` (16px, weight 400)
- **Height**: 40px
- **Hover State**: color `#005BD3`, textDecoration none

### Footer

#### Default Footer
- **Background**: `#FFFFFF`
- **Text Color**: `#000000`
- **Border Radius**: `{rounded.none}` (0px)
- **Border**: none
- **Font**: `{typography.body-lg}` (16px, weight 400, line-height 1.5)
- **Padding**: `0px 0px 0px 0px`
- **Width**: 1440px (full container)
- **Height**: 520.594px
- **Box Shadow**: none

## 5. Layout Principles

### Spacing System
The spacing scale is built on a **4px base unit** and follows a geometric progression for consistency and rhythm:
- **`{spacing.xxs}`** = 4px — micro spacing for icon-text pairs, tight padding
- **`{spacing.xs}`** = 8px — input padding, badge spacing, compact sections
- **`{spacing.sm}`** = 12px — button icon-text gaps, form field spacing
- **`{spacing.md}`** = 16px — default padding for cards and containers, section dividers
- **`{spacing.lg}`** = 24px — large section spacing, between major content blocks
- **`{spacing.xl}`** = 36px — hero spacing, major layout transitions
- **`{spacing.xxl}`** = 60px — full-screen spacing, top-level section breaks

**Usage Context**:
- **Micro** (`xxs`, `xs`): Form inputs, badge internals, icon spacing
- **Default** (`md`): Card padding, button padding, section gutters
- **Large** (`lg`, `xl`, `xxl`): Section breaks, hero spacing, layout breathing room

### Grid & Container
- **Max Container Width**: 1920px (measured across all breakpoints)
- **Section Padding (horizontal)**: `{spacing.sm}` (12px) at mobile (375px), consistent across all sizes
- **Grid Columns**: 
  - Mobile (375px–1024px): 1 column (single-column layout)
  - Desktop (1280px+): 3 columns (product grid layout)
- **Card Layout**: Product cards render in a 3-column grid at desktop, with each card at `{rounded.md}` (8px) border radius and `{spacing.md}` (16px) internal padding

### Whitespace Philosophy
Whitespace is deployed strategically to create clear content hierarchy and visual breathing room:
- **Vertical rhythm** dominates; sections are separated by `{spacing.lg}` (24px) minimum gaps
- **Product imagery** and promotional content are given generous vertical space to create impact
- **Text blocks** are never crowded; body text uses `{typography.body-md}` with 1.5 line-height for legibility
- **Navigation and header** sit within `{spacing.md}` (16px) gutters, creating a distinct top zone
- **Cards** and panels maintain internal padding of `{spacing.md}` (16px) to prevent text-to-edge clustering

### Border Radius Scale
- **`{rounded.none}`** = 0px — Footer, badges, modal backdrops (sharp, architecturally distinct)
- **`{rounded.xs}`** = 3px — Overlay elements, badge accents (subtle softness)
- **`{rounded.sm}`** = 4px — Outline buttons, form accents (minimal roundness)
- **`{rounded.md}`** = 8px — Cards, containers, content panels (moderate softness, default product card)
- **`{rounded.full}`** = 9999px — All buttons (pill-shaped), form inputs (pill-shaped), icon buttons (circular)

**Component Context**:
- Buttons and inputs are uniformly pill-shaped (`{rounded.full}`) for a modern, unified feel
- Cards use moderate rounding (`{rounded.md}`, 8px) to balance friendliness with professionalism
- Sharp corners (`{rounded.none}`) are reserved for footers and modal overlays, signaling structural/architectural elements

### Border Widths
- **Thin** = 1px — Default button borders, link borders, hairline dividers, form input borders
- **Usage**: Outline buttons use `2px solid {colors.accent-1}` for emphasis; form inputs use `1px solid {colors.hairline}` by default

## 6. Depth & Elevation

| Level | Treatment | Use |
|---|---|---|
| **Flat (Base)** | No shadow, `background: {colors.surface}` | Cards, panels, default surfaces |
| **Micro** | `rgba(0, 0, 0, 0.25) 0px 0px 5px 0px` | Custom overlays, subtle lifts |
| **Small** | `rgba(0, 0, 0, 0.4) 0px 0px 5px 1px` | Navigation bar, sticky headers |
| **Medium** | Composite: `rgba(0, 0, 0, 0) 0px 0px 0px 0px, rgba(0, 0, 0, 0) 0px 0px 0px 0px, rgba(0, 0, 0, 0.25) 0px 0px 5px 0px` | Complex layered elements, custom stacking |

**Shadow Philosophy**:
The system uses a **layered-micro elevation strategy**, where depth is suggested through subtle, near-transparent shadow layers rather than pronounced drops. This approach maintains the warm, approachable aesthetic while creating visual separation. Most surfaces (cards, panels) are flat; only navigation and interactive hover states introduce shadow. Icon buttons and promotional elements use micro shadows (`rgba(0, 0, 0, 0.25) -2px 2px 6px 0px`) to suggest they float slightly above the canvas, reinforcing their interactive nature.

### Opacity Levels
- **`0.50`** (50%) — Reduced emphasis, secondary interactive states, disabled overlays
- **`0.70`** (70%) — Intermediate transparency, hover states, semi-visible content

### Z-index / Layering
- **Base Layer** (`z-index: 1`) — Standard content, body text, default surfaces
- **Mid Layer** (`z-index: 2`) — Card elevation, slight depth separation
- **Upper Layer** (`z-index: 3`) — Hover states, interactive overlays
- **High Layer** (`z-index: 4`) — Modal-adjacent elements, dropdown menus
- **Very High** (`z-index: 9`) — Tooltips, popovers, secondary modals
- **Sticky** (`z-index: 100`) — Sticky navigation, persistent headers
- **High Sticky** (`z-index: 998`) — Semi-modal overlays, full-screen transitions
- **Top** (`z-index: 999`) — Modal backdrop, true full-screen modals, topmost UI layers

## 7. Do's and Don'ts

### Do
- **Use pill-shaped buttons and inputs** (`{rounded.full}`) consistently across all interactive surfaces for a cohesive, modern feel
- **Leverage weight contrast** (400 vs. 500–700) to create hierarchy without increasing font size unnecessarily
- **Apply `{spacing.md}` (16px) as default padding** for cards, containers, and section gutters; scale up only for major layout breaks
- **Maintain 1.5 line-height on body text** for readability and visual comfort across desktop and mobile
- **Use the primary brand blue** (`{colors.primary}` — `#0071FE`) for all critical CTAs, links, and active states; reserve the accent red (`{colors.accent}` — `#FF7272`) for secondary emphasis and hero zones
- **Stack elements vertically** with `{spacing.lg}` (24px) minimum gaps to create clear visual rhythm and breathing room
- **Deploy shadows sparingly**: only on navigation (small), overlays (micro), and interactive hover states to preserve the flat, approachable aesthetic
- **Apply caption-md-uppercase** (`{typography.caption-md-uppercase}`) with `1.4px` letter-spacing for all-caps brand labels and section headings to signal special status

### Don't
- **Do not round button corners** below `{rounded.full}` (pill); sharp-cornered buttons weaken the modern, unified interaction paradigm
- **Do not use arbitrary spacing values** outside the defined scale (`{spacing.xxs}` through `{spacing.xxl}`); maintain geometric consistency
- **Do not apply multiple shadows** to a single element; the system is micro and layered; one shadow per elevation level suffices
- **Do not shrink line-height below 1.2** on any typography role; readability and accessibility will suffer
- **Do not mix the neutral palette** (`{colors.canvas}`, `{colors.surface}`, `{colors.hairline}`) carelessly; each has a specific role (canvas = black background, surface = white content, hairline = borders)
- **Do not override the heading hierarchy** without strong justification; weight and size progression is deliberate and tested
- **Do not deploy dark-mode** or theme variants beyond what is measured; the system is built for a single light theme with warm earth-tone branding
- **Do not increase section padding** below `{spacing.md}` (16px) horizontally; the site uses consistent gutters even on mobile to maintain structure and readability

## 8. Responsive Behavior

### Breakpoints

| Viewport | Container Width | Grid Columns | Navigation Links | Menu Toggle | Largest Heading | Body Font | Section Padding (x) |
|---|---|---|---|---|---|---|---|
| **Mobile (375px)** | 1920px | 1 | 11 visible | Not present | 22.4px | 16px | 12px |
| **Tablet (768px)** | 1920px | 1 | 11 visible | Not present | 22.4px | 16px | 12px |
| **Large Tablet (1024px)** | 1920px | 1 | 11 visible | Not present | 22.4px | 16px | 12px |
| **Desktop (1280px)** | 1920px | 3 | 22 visible | Not present | 22.4px | 16px | 12px |
| **Large Desktop (1440px)** | 1920px | 3 | 22 visible | Not present | 22.4px | 16px | 12px |

**Key Insights**:
- **Container is fixed at 1920px** across all breakpoints (no responsive max-width scaling)
- **Grid reflow happens at 1280px**: mobile/tablet render 1 column (product cards stack vertically), desktop (1280px+) renders 3 columns
- **Navigation does not collapse**: all 11 primary links are visible at mobile, 22 at desktop; no hamburger menu is deployed
- **Typography does not scale**: heading and body sizes remain constant across all viewports (22.4px display, 16px body)
- **Section padding is consistent** at `{spacing.sm}` (12px) horizontally across all sizes (no scaling up at larger viewports)

### Touch Targets
- **Minimum interactive size**: 30px × 30px (icon buttons, circular elements)
- **Button height minimum**: 28px (small buttons), 44px (standard buttons), 45px (outline buttons)
- **Link padding**: `7px 20px 7px 20px` (40px height, pill-shaped) for comfortable touch on mobile
- **Form input padding**: `2px 15px 2px 15px` (28px height minimum) for easy tapping
- **Icon spacing**: `{spacing.sm}` (12px) minimum between adjacent interactive elements to prevent mis-taps

### Collapsing Strategy
- **Product grid**: collapses from 3 columns (desktop, 1280px+) to 1 column (mobile/tablet, <1280px); cards maintain `{rounded.md}` (8px) radius and `{spacing.md}` (16px) padding in both layouts
- **Navigation**: does not collapse; link count increases (11 → 22) at desktop but remains visible at all breakpoints; no hamburger toggle deployed
- **Section spacing**: remains at `{spacing.md}` (16px) gutters horizontally across all breakpoints; vertical spacing (`{spacing.lg}` between sections) is unchanged
- **Typography**: no scaling applied; body remains `16px`, headings remain `22.4px` on all devices
- **Images and hero zones**: scale proportionally with container; no aspect ratio distortion occurs as grid reflows

## 9. Agent Prompt Guide

### Quick Color Reference
- **Primary CTA & Links**: Brand Accent (`{colors.primary}` — `#0071FE`)
- **Secondary Accent / Hero**: Secondary Accent (`{colors.accent}` — `#FF7272`)
- **Default Background / Canvas**: Canvas (`{colors.canvas}` — `#000000`) for page frame; Surface (`{colors.surface}` — `#FFFFFF`) for content panels
- **Heading & Body Text**: `#000000` (Canvas) on Surface (`#FFFFFF`) backgrounds
- **Borders & Dividers**: Hairline (`{colors.hairline}` — `#EBEBEB`)
- **Info / Supportive State**: Info (`{colors.info}` — `#2E72D2`)
- **Decorative Accent**: Decorative Accent (`{colors.accent-1}` — `#B22A2E`) for badge text and subtle branding

### Iteration Guide
1. **All interactive elements are pill-shaped** (`{rounded.full}` = 9999px): buttons, form inputs, link badges. Enforce consistency by applying this radius to every interactive component.
2. **Typography hierarchy is driven by weight**, not size. Body is 400; headings and labels are 500–700. Use weight to signal importance before increasing size.
3. **Default padding is `{spacing.md}` (16px)** for cards, containers, and buttons. Scale horizontally only within the defined system (xxs through xxl); do not invent intermediate values.
4. **Navigation is flat and non-collapsing**. At all breakpoints, links remain visible (11 at mobile, 22 at desktop). No hamburger menu or overlay nav exists.
5. **Grid reflow occurs at 1280px**: 1 column below, 3 columns at and above. Container width (1920px) does not change; only column count adapts.
6. **Shadows are reserved for navigation (small) and interactive states (micro)**. Most surfaces are flat. Icon buttons use `rgba(0, 0, 0, 0.25) -2px 2px 6px 0px` to suggest lift.
7. **Color blocking is the primary depth strategy**, not shadows. Surface (`#FFFFFF`), accent zones (`#FF7272`, `#0071FE`), and neutral separators (`#EBEBEB`) create visual hierarchy.
8. **Body text is always 16px, 400 weight, 1.5 line-height** (or `{typography.body-lg}` equivalent). Do not adjust for mobile; consistency across breakpoints is intentional.
9. **Links default to `#000000` (Canvas) and transition to `#0071FE` (Primary) on hover with underline**. Small outlined links (`link-default-sm`) are always Primary on a transparent background.
10. **Form inputs and buttons use `1px {colors.hairline}` borders** by default. On focus, borders become `var(--textPriceNew)` (a brand-specific semantic color). Maintain pill shape and `{spacing.md}` padding.

## 10. Known Gaps

- **Interaction states are partially specified**: The extraction includes hover, focus, active, disabled, and focus-visible states for buttons, inputs, and links, but the CSS variable references (e.g., `var(--buttonColor)`, `var(--textPriceNew)`, `var(--backgroundHover)`) are site-specific and their exact hex values are not exposed in this extraction. Implementations should either interpolate these as brand-derived or request the authoritative CSS custom property definitions from the brand.
- **Gradient and decorative meshes**: No gradients, mesh overlays, or image filters were detected in the extracted styles. If the site uses CSS gradients or backdrop filters in hero zones or product cards, they are not documented here.
- **Dark mode and theme variants**: The extraction measured only a single light theme. If a dark-mode or alternative theme variant exists, it was not captured and is not represented in this document.
- **Cross-origin stylesheet coverage**: Some CSS may be served from cross-origin hosts and was not fully readable during extraction. Component-level detail (e.g., specific pseudo-element styles, nested component states) may be incomplete.
- **Animation and transition timing**: Transforms and opacity changes are recorded (e.g., `scale(0.98)` on active, `translate(0px)` on hover), but `transition` and `animation` properties (duration, easing functions) are not captured in this extraction.
- **Semantic status colors (error, success, warning)**: Only an `Info` color (`#2E72D2`) was extracted. No dedicated error-red, success-green, or warning-amber colors were measured on the captured page. If error/success states exist in forms or alerts, they use either derived colors or inline styles not present in the measured stylesheets.
- **Surfaces behind authentication**: The extraction analyzed only public-facing content on the homepage. Logged-in user dashboards, account pages, or checkout flows may have distinct design patterns not documented here.
- **Component count and coverage**: Only 1 page was analyzed. Components or patterns unique to product detail pages, basket, checkout, or admin surfaces are not included.
- **Custom CSS variables**: The site uses custom properties extensively (e.g., `var(--primary-color)`, `var(--buttonColorBundle)`, `var(--zs-gp-accent)`), but their true values are stored in :root or theme blocks that may not have been fully extracted. References to these are preserved as-is; implementers should check the live CSS custom properties to confirm current values.
- **Box-sizing and flex/grid specifics**: The exact flex-grow, grid-template-columns, and box-sizing declarations are not detailed in this extraction. Components are described by their visual outcome (e.g., "3-column grid at 1280px+") rather than by their CSS Grid syntax.