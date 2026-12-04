# Architecture and Interface Notes

## Folder structure

- `Models`: documented domain-model stubs (`Customer`, `Order`, `OrderItem`, `Product`, `OrderStatus`).
- `Forms`: Windows Forms screens and their paired `.Designer.cs` files.
- `Services`: shared presentation theme, screen navigation, and an empty order-service stub.
- `Assets`: reserved for logos, images, icons, and other visual resources.
- `Documentation`: navigation diagram and design notes.

## Visual design

- Cream: `#FAF6EB` — main form background.
- Olive green: `#5D6B41` — primary buttons and headings.
- Warm brown: `#5B3E2E` — body text.
- Honey gold: `#D6A649` — palette accent for future highlights.
- Seasonal sage: `#D2DCC2` — restrained seasonal accent.
- Soft white: `#FFFDF8` — input backgrounds.

The prototype uses Segoe UI for readable controls and a Georgia heading for a warm, bakery-like feel.
Controls are sized for mouse or touch interaction, with explicit labels and tab indexes.

## Phase 2 scope

These forms are nonfunctional prototypes. Sample selections are not saved, sign-in is not authenticated,
and no business rules or persistence are implemented. The code establishes a visual and navigation plan
for later phases.
