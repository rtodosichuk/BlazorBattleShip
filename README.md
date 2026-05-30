# Blazor Battleship

A full-featured **Battleship** game built with **Blazor**, featuring both server-side and WebAssembly (WASM) client-side components. Play against the computer with an intuitive board-based interface styled with Tailwind CSS.

## 🎮 Features

- **Interactive Gameplay** - Play Battleship against an AI opponent
- **Board Setup** - Strategically place your ships before battle begins
- **Game State Management** - Real-time game state tracking and updates
- **Hit/Miss Indicators** - Visual feedback for ship placements and attacks
- **Victory Dialog** - Celebratory message when you win
- **Responsive UI** - Clean, modern interface built with Tailwind CSS
- **Hybrid Rendering** - Combines server-side and client-side (WASM) rendering for optimal performance

## 🏗️ Architecture

### Project Structure

```
BlazorBattleship/
├── BlazorBattleship/              # Server-side project (ASP.NET Core Blazor)
│   ├── Program.cs                 # Application setup and configuration
│   ├── Components/
│   │   ├── App.razor              # Root component
│   │   ├── Routes.razor           # Routing configuration
│   │   ├── Dialog.razor           # Reusable dialog component
│   │   ├── CascadingSettings.razor # Settings cascade to components
│   │   ├── Layout/
│   │   │   └── MainLayout.razor   # Main layout structure
│   │   └── Pages/
│   │       ├── Home.razor         # Home page
│   │       ├── Weather.razor      # Weather component example
│   │       └── Error.razor        # Error page
│   ├── wwwroot/
│   │   ├── style.css              # Generated Tailwind CSS
│   │   └── tailwinds.css          # Tailwind CSS source
│   └── BlazorBattleship.csproj    # Server project configuration
│
├── BlazorBattleship.Client/       # Client-side WASM project
│   ├── Program.cs                 # WASM app entry point
│   ├── Components/
│   │   ├── VictoryDialog.razor    # Victory message component
│   │   ├── ShipsHitIndicator.razor# Ship status indicator
│   │   ├── Loading.razor          # Loading state component
│   │   ├── DrawShip.razor         # Ship rendering component
│   │   ├── DrawPeg.razor          # Game board peg/cell component
│   │   └── _Imports.razor         # WASM component imports
│   ├── Pages/
│   │   ├── VsComputer.razor       # Main game page
│   │   ├── BoardSetup.razor       # Ship placement page
│   │   ├── BoardPlay.razor        # Active gameplay page
│   │   └── Counter.razor          # Counter example page
│   └── BlazorBattleship.Client.csproj # Client project configuration
│
├── BlazorBattleship.sln           # Solution file
└── README.md                      # This file
```

### Technology Stack

- **Framework**: .NET 9.0
- **UI Framework**: Blazor (Server-side + WebAssembly)
- **Rendering**: Interactive Server Components + Interactive WebAssembly Components
- **Styling**: Tailwind CSS
- **Language**: C# with nullable reference types enabled

### Project Configuration

**Server Project (BlazorBattleship)**
- SDK: Microsoft.NET.Sdk.Web
- Target Framework: .NET 9.0
- References the Client project to enable WASM component embedding
- Uses `Microsoft.AspNetCore.Components.WebAssembly.Server` for hosting WASM apps

**Client Project (BlazorBattleship.Client)**
- SDK: Microsoft.NET.Sdk.BlazorWebAssembly
- Target Framework: .NET 9.0
- Runs in the browser as WebAssembly
- Uses `Microsoft.AspNetCore.Components.WebAssembly` for client-side rendering

## 🚀 Getting Started

### Prerequisites

- **.NET 9.0 SDK** - [Download](https://dotnet.microsoft.com/download)
- **Node.js & npm** - For Tailwind CSS CLI (optional if using pre-compiled CSS)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd BlazorBattleship
   ```

2. **Install .NET dependencies**
   ```bash
   dotnet restore
   ```

3. **Install npm dependencies**
   ```bash
   npm install
   ```

### Running the Application

#### Option 1: Run Server + Client Together
```bash
dotnet run --project BlazorBattleship/BlazorBattleship.csproj
```
Then navigate to `https://localhost:5001` (or the displayed URL)

#### Option 2: Development Mode with Tailwind Watch
In one terminal, start the Tailwind CSS compiler:
```bash
npx @tailwindcss/cli -i ./BlazorBattleship/wwwroot/tailwinds.css -o ./BlazorBattleship/wwwroot/style.css --watch
```

In another terminal, start the application:
```bash
dotnet run --project BlazorBattleship/BlazorBattleship.csproj
```

## 🎨 Styling with Tailwind CSS

This project uses **Tailwind CSS** for styling. The styling pipeline works as follows:

### Initial Setup
Install Tailwind CSS CLI:
```bash
npm install tailwindcss @tailwindcss/cli
```

### Source File
- **Input**: `BlazorBattleship/wwwroot/tailwinds.css` (contains `@import "tailwindcss"`)
- **Output**: `BlazorBattleship/wwwroot/style.css` (compiled CSS)

### Development Workflow
Run the Tailwind CSS compiler in watch mode to automatically recompile CSS as you make changes:
```bash
npx @tailwindcss/cli -i ./BlazorBattleship/wwwroot/tailwinds.css -o ./BlazorBattleship/wwwroot/style.css --watch
```

## 🎯 Game Components

### Pages
- **Home** - Landing page with game introduction
- **BoardSetup** - Place your ships on the board before battle
- **BoardPlay** - Active gameplay against the computer
- **VsComputer** - Main game orchestration page

### Components
- **VictoryDialog** - Displays when the player wins
- **ShipsHitIndicator** - Shows the status of your ships (hits/sinks)
- **Loading** - Loading state display
- **DrawShip** - Renders individual ships on the board
- **DrawPeg** - Renders individual cells/pegs on the game board
- **Dialog** - Reusable generic dialog component

## 📦 Key Dependencies

- `Microsoft.AspNetCore.Components.WebAssembly.Server` v9.0.3 - WASM hosting support
- `Microsoft.AspNetCore.Components.WebAssembly` v9.0.3 - WASM runtime

## 🔧 Development Tips

### Hot Reload
Both server and WASM components support hot reload during development for faster iteration.

### Debugging WASM
When running in development mode (`if (app.Environment.IsDevelopment())`), WASM debugging is enabled via `app.UseWebAssemblyDebugging()`.

### Static Assets
Static files (CSS, JavaScript, images) are automatically mapped using `app.MapStaticAssets()`.

## 🛡️ Security Features

- **Antiforgery Protection** - Enabled via `app.UseAntiforgery()`
- **HTTPS Redirection** - Automatic HTTPS enforcement with `app.UseHttpsRedirection()`
- **HSTS** - HTTP Strict Transport Security enabled in production (30 days default)
- **Exception Handling** - Centralized error handling with the Error page

## 🚢 Production Deployment

### Build for Production
```bash
dotnet publish -c Release -o ./publish
```

### Environment Configuration
- Production mode disables WASM debugging
- Exception handling redirects errors to the Error page
- HSTS is enforced

## 📝 Project Notes

- Uses **.NET 9.0** with C# latest features (nullable reference types, implicit usings)
- Implements **Nullable reference types** across the codebase
- Uses **Interactive rendering modes** to optimize performance:
  - Server-side rendering for SEO and initial page load
  - WebAssembly rendering for client-side interactivity

## 🤝 Contributing

Feel free to fork this project and submit pull requests for improvements!

## 📄 License

[Add your license here]

---

**Happy Gaming!** ⛵🎯
