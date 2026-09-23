// TC-only: the SigHook source generator emits ISigScanner unqualified. api13 keeps it in
// Dalamud.Game (API15 moved it), so alias just the one type instead of importing the namespace.
global using ISigScanner = Dalamud.Game.ISigScanner;
