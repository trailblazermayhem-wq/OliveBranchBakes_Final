# Olive Branch Bakes — Phase 2 Navigation Diagram

```mermaid
flowchart TD
    W[Welcome Form]
    O[Customer Ordering Form]
    A[Customer Account Form]
    S[Order Summary Form]
    L[Administrator Login Form]
    C[Administrator Console]

    W --> O
    W --> A
    W --> L
    O --> S
    O --> A
    O --> W
    A --> O
    A --> W
    S --> O
    S --> A
    S --> W
    L --> C
    L --> W
    C --> O
    C --> S
    C --> W
```

All six required screens are represented. The buttons provide navigation for prototype review only.
Authentication, account persistence, order submission, pricing, and order management are not implemented.
