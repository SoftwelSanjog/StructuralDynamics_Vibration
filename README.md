# Structural Dynamics & Vibration Analysis Tool

**Version:** 1.0.1
**Developer:** Er. Sanjog Shakya
**Affiliation:** Masters in Earthquake Engineering, Khwopa Engineering College
**Platform:** Windows Forms (.NET / VB.NET)
**Plotting Library:** NPlot

---

## Overview

This application is a Single-Degree-of-Freedom (SDOF) vibration analysis tool intended for structural and earthquake engineering education and practice. It computes and visualizes time-history displacement responses for four fundamental vibration cases, providing both graphical plots and tabulated numerical results. The MDI (Multiple Document Interface) shell allows all analysis modules to remain open simultaneously.

---

## Application Architecture

```
frmMain  (MDI Parent)
├── frmFreeUndamped       ← Undamped Free Vibration
├── frmFreeDamped         ← Damped Free Vibration
├── frmForcedUndamped     ← Undamped Forced Vibration
├── frmDampedForced       ← Damped Forced Vibration
├── frmdampedfreecomparision ← Multi-damping comparison view
└── frmBrowser            ← Built-in HTML help viewer

Class\Vibration\
├── UndampedFreeVibration.vb
├── DampedFreeVibration.vb
├── UndampedForcedVibration.vb
└── DampedForcedVibration.vb

Interface\
└── IGraphDrawable.vb     ← Contract for all vibration classes

Class\
└── Generic.vb            ← Shared utility (chart export to image)
```

### Design Pattern: `IGraphDrawable`

All four vibration classes implement the `IGraphDrawable` interface:

```vb
Public Interface IGraphDrawable
    Sub DrawGraph(plot2d As NPlot.Windows.PlotSurface2D,
                  Optional ByVal dgv As DataGridView = Nothing)
End Interface
```

This uniform contract means every analysis module can be rendered to a 2D plot surface and optionally populate a data grid, making the UI layer completely decoupled from the mathematics.

---

## Analysis Modules

---

### 1. Undamped Free Vibration

**Form:** `frmFreeUndamped`
**Class:** `UndampedFreeVibration`
**Menu path:** Free Vibration → Undamped

#### Theory

An undamped SDOF system set into motion by initial conditions oscillates indefinitely at its natural frequency. No energy is dissipated.

**Governing equation:**

```
mü(t) + ku(t) = 0
```

**Closed-form solution:**

```
u(t) = u₀·cos(ωₙt) + (v₀/ωₙ)·sin(ωₙt)
```

Where:
- `ωₙ = 2π / T` — natural circular frequency (rad/s)
- `u₀` — initial displacement
- `v₀` — initial velocity
- `T` — natural period

#### Input Parameters (via PropertyGrid)

| Parameter | Symbol | Description |
|-----------|--------|-------------|
| Time Period | T | Natural period of the structure (s) |
| Initial Displacement | u₀ | Displacement at t=0 |
| Initial Velocity | v₀ | Velocity at t=0 |
| Time | t | Total analysis duration (integer steps) |
| Show Grid | — | Toggle grid lines on chart |
| Fill Curve | — | Toggle area fill under response curve |

#### Default Values on Load
`T=20, u₀=0, v₀=10, t=100`

#### Output
- **Plot:** Single blue curve — Displacement u(t) vs Time t
- **Data Table columns:** Sn, t, u(t)

---

### 2. Damped Free Vibration

**Form:** `frmFreeDamped`
**Class:** `DampedFreeVibration`
**Menu path:** Free Vibration → Damped

#### Theory

Introduces viscous damping, causing the oscillation amplitude to decay exponentially over time. The system returns to equilibrium without external forcing.

**Governing equation:**

```
mü(t) + cu̇(t) + ku(t) = 0
```

**Closed-form solution (underdamped, ζ < 1):**

```
u(t) = e^(-ζωₙt) · [ u₀·cos(ωᴅt) + ((v₀ + u₀·ζωₙ)/ωᴅ)·sin(ωᴅt) ]
```

Where:
- `ζ` — damping ratio (fraction of critical damping)
- `ωₙ = 2π / T` — undamped natural frequency
- `ωᴅ = ωₙ·√(1 - ζ²)` — damped natural frequency

#### Input Parameters (via PropertyGrid)

| Parameter | Symbol | Description |
|-----------|--------|-------------|
| Time Period | T | Natural period (s) |
| Initial Displacement | u₀ | Displacement at t=0 |
| Initial Velocity | v₀ | Velocity at t=0 |
| Damping Ratio | ζ | Fraction of critical damping (e.g., 0.05 = 5%) |
| Time | t | Total analysis duration (integer steps) |
| Show Grid | — | Toggle grid lines |
| Fill Curve | — | Toggle area fill |

#### Default Values on Load
`T=20, u₀=0, v₀=10, ζ=0.2 (20%), t=100`

#### Output
- **Plot:** Single dark-blue exponentially decaying curve. Title shows ζ%, T, u₀, v₀.
- **Data Table columns:** Sn, t, u(t)

---

### 3. Undamped Forced Vibration

**Form:** `frmForcedUndamped`
**Class:** `UndampedForcedVibration`
**Menu path:** Forced Vibration → Undamped

#### Theory

An undamped SDOF system subjected to a harmonic forcing function `P(t) = P₀·sin(ωt)`. The total response is the superposition of the transient (free) and steady-state (particular) solutions.

**Governing equation:**

```
mü(t) + ku(t) = P₀·sin(ωt)
```

**Solution:**

Let β = ω/ωₙ (frequency ratio), ust = P₀/k (static deflection)

```
u_transient(t) = A·cos(ωₙt) + B·sin(ωₙt)
u_steady(t)    = C·sin(ωt)
u_total(t)     = u_transient(t) + u_steady(t)
```

Where coefficients are:
```
C = (P₀/k) · 1/(1 - β²)
B = v₀/ωₙ - (P₀/k) · β/(1 - β²)
A = u₀
```

#### Input Parameters (via PropertyGrid)

| Parameter | Symbol | Description |
|-----------|--------|-------------|
| Initial Displacement | u₀ | Displacement at t=0 |
| Initial Velocity | v₀ | Velocity at t=0 |
| Forcing Frequency | ω | Excitation frequency (rad/s) |
| Natural Frequency | ωₙ | System natural frequency (rad/s) |
| Applied Force | P₀ | Amplitude of harmonic forcing |
| Stiffness | K | System stiffness |
| Time | t | Total analysis duration |
| Time Step | Δt | Increment for numerical time array |
| Show Grid | — | Toggle grid lines |

#### Default Values on Load
`u₀=0, v₀=75, ω=1, ωₙ=5, P₀=50, K=2, t=10, Δt=0.1`

#### Output
- **Plot:** Three curves:
  - **Blue** — Transient (free vibration component)
  - **Red** — Steady-state (forced component)
  - **Green** — Total response
- **Data Table columns:** Sn, t, u(t)\_Transient, u(t)\_Steady, u(t)\_total
- **Export:** Save chart as JPEG or BMP via File → Save As

#### Note on Resonance
When ω → ωₙ (β → 1), the denominator `1 - β²` approaches zero, producing unbounded steady-state amplitude — the resonance condition.

---

### 4. Damped Forced Vibration

**Form:** `frmDampedForced`
**Class:** `DampedForcedVibration`
**Menu path:** Forced Vibration → Damped

#### Theory

The most general SDOF case — a damped system under harmonic excitation. The transient response decays with time, leaving only the steady-state harmonic response in the long run.

**Governing equation:**

```
mü(t) + cu̇(t) + ku(t) = P₀·sin(ωt)
```

**Solution:**

Let β = ω/ωₙ, ωᴅ = ωₙ·√(1 - ζ²)

```
u_transient(t) = e^(-ζωₙt) · [ A·cos(ωᴅt) + B·sin(ωᴅt) ]
u_steady(t)    = C·sin(ωt) + D·cos(ωt)
u_total(t)     = u_transient(t) + u_steady(t)
```

Where:
```
C = (P₀/k) · (1 - β²) / [(1 - β²)² + (2ζβ)²]
D = (P₀/k) · (-2ζβ)  / [(1 - β²)² + (2ζβ)²]
A = u₀ - D
B = (v₀ + (u₀ - D)·ζ·ωₙ - C·ω) / ωᴅ
```

#### Input Parameters (via PropertyGrid)

| Parameter | Symbol | Description |
|-----------|--------|-------------|
| Initial Displacement | u₀ | Displacement at t=0 |
| Initial Velocity | v₀ | Velocity at t=0 |
| Forcing Frequency | ω | Excitation frequency (rad/s) |
| Natural Frequency | ωₙ | System natural frequency (rad/s) |
| Damped Natural Frequency | ωᴅ | Read-only: computed as ωₙ·√(1−ζ²) |
| Applied Force | P₀ | Amplitude of harmonic forcing |
| Stiffness | K | System stiffness |
| Damping Ratio | ζ | Fraction of critical damping |
| Time | T | Total analysis duration |
| Time Step | Δt | Increment for numerical time array |
| Show Grid | — | Toggle grid lines |

#### Default Values on Load
`u₀=0, v₀=50, ω=1, ωₙ=10, P₀=10, K=2, ζ=0.03 (3%), t=10, Δt=0.01`

#### Output
- **Plot:** Three curves:
  - **Blue** — Transient state (decays exponentially)
  - **Red** — Steady-state (persists)
  - **Green** — Total response
- **Data Table columns:** Sn, t, u(t)\_Transient, u(t)\_Steady, u(t)\_total

---

### 5. Damped Free Vibration Comparison

**Form:** `frmdampedfreecomparision`
**Menu path:** Tools → Damped Vibration Comparison

#### Purpose

Displays four damped free vibration plots simultaneously in a 2×2 grid, each at a different damping ratio. This allows direct visual comparison of how increasing damping affects the decay rate and number of oscillation cycles.

#### Damping Ratios Compared

| Panel | Damping Ratio (ζ) |
|-------|-------------------|
| Top-Left | 2% (0.02) |
| Top-Right | 5% (0.05) |
| Bottom-Left | 10% (0.10) |
| Bottom-Right | 20% (0.20) |

All panels share the same base parameters: `T=10, u₀=10, v₀=10, t=100`

#### Interaction
- Clicking any panel activates it, loading its parameters into the shared PropertyGrid on the side.
- Editing a property in the PropertyGrid instantly re-draws only the selected panel.
- The active panel can be exported to JPEG or BMP via File → Save As.

---

## Built-in Help Browser

**Form:** `frmBrowser`
**Menu path:** Theory → [module name]

Each vibration module has a corresponding HTML help page bundled in the `support\` folder. The in-application browser (`WebBrowser1`) loads these pages locally, providing theoretical background, derivations, and formula references without requiring internet access.

| Menu Item Tag | HTML File Loaded |
|---------------|-----------------|
| `undampedfree` | `support\undampedfreevibration.htm` |
| `dampedfree` | `support\dampedfreevibration.htm` |
| `undampedforced` | `support\undampedforcedvibration.htm` |
| `dampedforced` | `support\dampedforcedvibration.htm` |

---

## Common UI Features Across All Modules

### PropertyGrid-Driven Input
All parameters are edited through a `PropertyGrid` control. Each property is decorated with `[Description]` and `[Category]` attributes so they appear with helpful labels. Changing any value immediately triggers `DrawGraph()` — no submit button required.

### Interactive Plot (NPlot)
All plots support:
- **Horizontal drag** — pan left/right
- **Vertical drag** — pan up/down
- **Axis drag** — zoom by dragging axes
- **Anti-aliased rendering** — smooth curve display (`SmoothingMode.AntiAlias`)
- **Legend** — positioned inside the plot, top-right
- **Reference line** — horizontal line at u(t) = 0 (equilibrium)

### Tabulated Data Grid
Each form includes a `DataGridView` that is populated row-by-row alongside graph computation. Values are rounded to 3 decimal places.

### Chart Export
Available on Undamped Forced form and the Comparison form:
- **File menu → Save As** → SaveFileDialog
- Supported formats: JPEG (`.jpg`), Bitmap (`.bmp`)
- Implemented in `Generic.createImage()` by rendering the `PlotSurface2D` control to a `Bitmap`

### MDI Window Management
The main form (`frmMain`) provides window layout controls:
- **Cascade** — overlapping windows
- **Tile Vertically** — side-by-side
- **Tile Horizontally** — stacked
- **Close All** — closes all child forms

Each module is opened as a singleton — if a form of that type is already open it is maximized and brought to focus rather than creating a duplicate instance.

---

## Mathematical Quick Reference

| Case | Key Formula | Parameters |
|------|-------------|-----------|
| Undamped Free | `u(t) = u₀cos(ωₙt) + (v₀/ωₙ)sin(ωₙt)` | T, u₀, v₀ |
| Damped Free | `u(t) = e^(−ζωₙt)[u₀cos(ωᴅt) + (…)sin(ωᴅt)]` | T, u₀, v₀, ζ |
| Undamped Forced | `u(t) = Transient + C·sin(ωt)` | ω, ωₙ, P₀, K, u₀, v₀ |
| Damped Forced | `u(t) = e^(−ζωₙt)(…) + C·sin(ωt) + D·cos(ωt)` | ω, ωₙ, ζ, P₀, K, u₀, v₀ |

---

## Dependencies

| Library | Purpose |
|---------|---------|
| **NPlot** | 2D scientific plotting (LinePlot, FilledRegion, Grid, Legend, HorizontalLine, PlotSurface2D interactions) |
| **.NET Windows Forms** | UI framework, MDI host, PropertyGrid, DataGridView, WebBrowser |
| **System.Drawing** | Bitmap export, Pen colors, SmoothingMode |

---

## File Structure

```
StructuralDynamics_Vibration\
├── frmMain.vb                          ← MDI parent / navigation shell
├── Class\
│   ├── Generic.vb                      ← Shared: chart-to-image export
│   └── Vibration\
│       ├── UndampedFreeVibration.vb    ← SDOF undamped free
│       ├── DampedFreeVibration.vb      ← SDOF damped free
│       ├── UndampedForcedVibration.vb  ← SDOF undamped forced
│       └── DampedForcedVibration.vb    ← SDOF damped forced
├── Forms\
│   ├── frmFreeUndamped.vb              ← UI for undamped free
│   ├── frmFreeDamped.vb                ← UI for damped free
│   ├── frmForcedUndamped.vb            ← UI for undamped forced
│   ├── frmDampedForced.vb              ← UI for damped forced
│   ├── frmdampedfreecomparision.vb     ← 4-panel damping comparison
│   └── frmBrowser.vb                   ← In-app HTML help viewer
├── Interface\
│   └── IGraphDrawable.vb               ← Shared plotting contract
└── support\
    ├── undampedfreevibration.htm        ← Theory help: undamped free
    ├── dampedfreevibration.htm          ← Theory help: damped free
    ├── undampedforcedvibration.htm      ← Theory help: undamped forced
    └── dampedfreevibration.htm          ← Theory help: damped forced
```
