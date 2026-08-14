# UK Change Calculator

A simple ASP.NET Core MVC application that calculates the change to be returned for a UK currency transaction and displays the change using UK denominations, starting with the largest denomination.

## Task

Given:

* An amount of money provided by the customer
* The purchase price of a product

The application calculates the change and displays the denominations required to make that change.

### Example

**Amount Given:** £20.00

**Product Price:** £5.50

**Change:** £14.50

The application returns:

* 1 x £10
* 2 x £2
* 1 x 50p

The denominations are always calculated from largest to smallest.

## Technologies Used

* C#
* ASP.NET Core MVC
* Razor Views
* HTML5
* CSS3
* Bootstrap
* Dependency Injection
* Data Annotations
* .NET 8

## Project Structure

```text
ChangeCalculatorMvc
│
├── Controllers
│   └── HomeController.cs
│
├── Models
│   └── ChangeCalculatorViewModel.cs
│
├── Services
│   ├── IChangeCalculatorService.cs
│   └── ChangeCalculatorService.cs
│
├── Views
│   ├── Home
│   │   └── Index.cshtml
│   │
│   └── Shared
│       └── _Layout.cshtml
│
├── wwwroot
│   ├── css
│   ├── js
│   └── lib
│
├── Program.cs
├── appsettings.json
└── README.md
```

## Requirements

Before running the application, install:

* .NET 8 SDK
* Visual Studio 2022 or Visual Studio Code
* A web browser

You can verify the .NET SDK installation using:

```bash
dotnet --version
```

The installed version should be compatible with the project's target framework.

## How to Run

1. Clone the repository:

   git clone https://github.com/Mahender-Pothagani/ChangeCalculatorMvc.git

2. Open the project folder.

3. Open `ChangeCalculatorMvc.sln` or the project in Visual Studio.

4. Restore NuGet packages:

   dotnet restore

5. Build the application:

   dotnet build

6. Run the application:

   dotnet run

7. Open the URL shown in the terminal/browser.
### Option 1 – Visual Studio

1. Clone or download the GitHub repository.
2. Open the `.sln` file in Visual Studio.
3. Restore NuGet packages if required.
4. Build the solution:

```text
Build → Build Solution
```

5. Run the application using:

```text
F5
```

or:

```text
Ctrl + F5
```

6. The application will open in the browser.

### Option 2 – Command Line

Open a terminal in the project directory.

Restore dependencies:

```bash
dotnet restore
```

Build the application:

```bash
dotnet build
```

Run the application:

```bash
dotnet run
```

The terminal will display the local application URL. Open that URL in a web browser.

## How to Use

1. Enter the amount given by the customer.
2. Enter the product price.
3. Click **Calculate Change**.
4. The application displays:

   * Total change
   * Denomination breakdown
   * Amount given
   * Product price

Click **Reset** to clear the calculation.

## Validation

The application validates the following:

* Amount given is required.
* Product price is required.
* Both values must be greater than zero.
* Amount given must be greater than or equal to the product price.

### Example

If:

```text
Amount Given: £5.00
Product Price: £7.00
```

The application displays an appropriate validation error because the customer has not provided enough money.

## Test Cases

| Amount Given | Product Price |  Expected Change |
| -----------: | ------------: | ---------------: |
|       £20.00 |         £5.50 |           £14.50 |
|       £10.00 |        £10.00 |        No change |
|        £5.00 |         £7.00 | Validation error |
|       £20.00 |        £19.99 |            £0.01 |
|       £20.00 |         £0.01 |           £19.99 |

### Example Test

```text
Amount Given: £20.00
Product Price: £5.50
```

Expected:

```text
Change: £14.50

1 x £10
2 x £2
1 x 50p
```

## UK Denominations

The calculator uses the following denominations, from largest to smallest:

```text
£50
£20
£10
£5
£2
£1
50p
20p
10p
5p
2p
1p
```

The calculation uses the largest possible denomination first.

## Architecture

The application follows a simple MVC architecture.

```text
User
  │
  ▼
Index.cshtml
  │
  ▼
HomeController
  │
  ▼
IChangeCalculatorService
  │
  ▼
ChangeCalculatorService
  │
  ▼
ChangeCalculatorViewModel
  │
  ▼
Index.cshtml
```

### Controller

`HomeController` handles:

* HTTP GET request
* HTTP POST request
* Model validation
* Validation of amount versus product price
* Calling the change calculation service

### Service

`ChangeCalculatorService` contains the calculation logic.

The controller does not contain the denomination calculation algorithm. The calculation is separated into the service layer.

### ViewModel

`ChangeCalculatorViewModel` contains:

* Amount given
* Product price
* Change amount
* Denomination results
* Error message

## Dependency Injection

The change calculator service is registered in `Program.cs`:

```csharp
builder.Services.AddScoped<IChangeCalculatorService, ChangeCalculatorService>();
```

The controller receives the service through constructor dependency injection.

## Notes

No database is required for this application.

No external date/time libraries or third-party services are required.

The application is self-contained and can be built and run locally using the .NET SDK.

## Author

Developed by Mahendar Pothagani

© 2026 UK Change Calculator
