# Olive Branch Bakes — Phase 2

This Visual Studio Windows Forms project extends the supplied OliveBranchBakes project with a prototype
solution structure and navigation plan.

## Open the project

1. Extract the ZIP file to a normal folder (not inside another ZIP).
2. Open `OliveBranchBakes.sln` in Visual Studio 2022.
3. If Visual Studio asks to install a .NET workload, install **.NET desktop development**.
4. Set `OliveBranchBakes` as the startup project if it is not already selected.
5. Build the solution, then press **F5** to run it.

The application opens to the Welcome Form. Use the buttons to move among the prototype screens.
The customer ordering form is a nonfunctional layout preview; it does not save orders or process payments.

## Visual Studio Designer

Each Phase 2 screen in `Forms` has a code file and a paired `.Designer.cs` file. In Solution Explorer,
expand a form's code file to see the Designer file, then right-click the main `.cs` file and select
**View Designer**. If the designer reports an error, copy the first exception message (not only the stack
trace) so it can be diagnosed accurately.

## Submission notes

Keep the `.sln`, `.csproj`, source files, and documentation. Do not include `.vs`, `bin`, or `obj` folders
in the submission ZIP. See `Documentation/NavigationDiagram.md` and `Documentation/ArchitectureAndDesign.md`.

## Scope boundary

Phase 2 provides structure, screen prototypes, and navigation only. Authentication, order persistence,
product pricing, validation, and business workflows are reserved for later phases.
