This was part of an exam(i useed this to study for my resit)
# WPF Restaurant Odisee — completed project

The starter project contained deliberately incomplete code across the domain classes, CSV functions, and event handlers. The corrected version builds for `.NET 8.0-windows` with no errors or warnings.

## What was completed

### `Bestelling.cs`

- Renamed the incorrectly declared status enum to `Status`.
- Added the four states: `Opgenomen`, `InBereiding`, `Klaar`, and `Geserveerd`.
- Changed the order properties to their real object types: `Klant`, `Ober`, and `MenuItem`.
- Added a `Status` property.
- Completed the constructor and made every new order start as `Opgenomen`.
- Corrected `ToString()` so it summarizes the order using its related objects.

### `MenuItem.cs` and `Menu.cs`

- Moved the `MenuItem` constructor and `ToString()` inside the class and fixed the `Beschrijving` spelling error.
- Added a private menu list and a read-only public view of it.
- Implemented `AddMenuItem()` and `ClearMenu()`.
- Added a null check before an item can be added.

### `IBestellingLogger`, `Ober`, and `Kok`

- Defined one consistent method: `GeefStatusBestelling(Bestelling bestelling)`.
- Both employees now implement that exact method.
- The waiter reports when an order is recorded; the cook reports the new dish status.
- Corrected the cook constructor so it calls the base `Persoon` constructor.

### `InvalidNumberOfFieldsException.cs`

- Made the custom type inherit from `Exception`.
- Added a normal constructor that passes the message to the base exception.

### `MainWindow.xaml.cs`

- Correctly fills `_personeel` with three waiters and two cooks.
- Imports a selected CSV file, skips its header, ignores blank lines, validates two fields per row, parses prices, and fills the menu.
- Shows useful errors for invalid rows or prices.
- Uses `OpenFileDialog` and `SaveFileDialog` correctly, including cancel handling.
- Exports every order to UTF-8 CSV with a header and safely quotes text containing commas, quotes, or line breaks.
- Preserves invariant number formatting in CSV so exports remain machine-readable.

### `MainWindow.xaml`

- Added the missing order-status column to the list so the existing status-color triggers and status update action are visible to the user.

## Application flow

1. Click **Importeer menu** and select `menu.csv`.
2. Enter a customer and table number, then select a waiter and dish.
3. Click **Voeg bestelling toe**. A new order begins with status `Opgenomen`.
4. Select an order in the center list. Choose a cook and a new status on the right.
5. Click **Status bijwerken** to update it.
6. Click **Exporteer shift** to save all orders as a CSV file.

## Validation

Verified with `dotnet build`: **0 warnings, 0 errors**.
