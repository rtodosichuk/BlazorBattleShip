# Blazor Battleship

A web-based implementation of the classic Battleship game built with Blazor, featuring modern web technologies and responsive design.

## 🚀 Technologies Used

- .NET 9.0
- Blazor Web App
- TailwindCSS
- Bootstrap

## ✨ Features

- Modern web interface using Blazor components
- Responsive design with TailwindCSS and Bootstrap
- Client-side JavaScript integration capabilities
- Custom dialog component system
- Cascading settings management
- Interactive rendering modes support
- Configuration-driven architecture

## 🎯 Application Architecture

### Rendering Modes
The application utilizes Blazor's flexible rendering capabilities:
- Server-Side Rendering (SSR) for initial fast page loads
- Interactive components for dynamic user interactions
- Static rendering for performance-optimized content

### Component Architecture
The app follows a component-based architecture with:
- Shared layout components for consistent UI
- Page components for main game features
- Dialog system for modals and notifications
- Cascading settings for global state management

## 📁 Project Structure

```
Components/
├── Layout/
│   └── MainLayout.razor      # Main application layout
├── Pages/
│   ├── Error.razor          # Error handling page
│   └── Home.razor           # Main game interface
├── Dialog.razor             # Custom dialog system
├── CascadingSettings.razor  # Global settings management
└── Routes.razor             # Application routing
```

### Static Assets
The `wwwroot/` directory contains all web-addressable files:
- `app.css`: Application-specific styles
- `tailwind.config.js`: TailwindCSS configuration
- `scripts/`: JavaScript interop files
- `images/`: Game assets and images
- `lib/`: Third-party library files

### Configuration Files
- `appsettings.json`: Base application settings
- `appsettings.Development.json`: Development-specific settings
- `tailwind.extension.json`: TailwindCSS extension settings

## 🛠️ Setup and Installation

1. Prerequisites:
   - .NET 9.0 SDK
   - A modern web browser
   - Visual Studio 2022 or Visual Studio Code

2. Clone the repository:
   ```bash
   git clone [your-repository-url]
   ```

3. Navigate to the project directory:
   ```bash
   cd BlazorBattleship
   ```

4. Restore dependencies:
   ```bash
   dotnet restore
   ```

5. Run the application:
   ```bash
   dotnet run
   ```

## 🎮 Development

The project uses standard Blazor development practices:
- Component-based architecture
- CSS bundling with TailwindCSS
- Static web assets management
- Browser debugging support

## 🔧 Configuration and Scripts

### Application Settings
The application uses ASP.NET Core's configuration system with multiple layers:
- `appsettings.json`: Base configuration settings
- `appsettings.Development.json`: Development environment overrides
- Environment variables and command-line arguments (at runtime)

### Blazor Script Integration
The Blazor runtime is integrated via:
```html
<script src="_framework/blazor.web.js"></script>
```
Located in the Components/App.razor file, this script enables:
- Interactive component rendering
- Client-side event handling
- JavaScript interoperability

### Styling Configuration
Style management is handled through:
- `tailwind.config.js`: TailwindCSS configuration
- `tailwinds.css`: Base TailwindCSS styles
- `app.css`: Custom application styles

## 🔍 Debugging and Development

### Development Tools
- Visual Studio 2022 or VS Code with C# extension
- Browser developer tools for client-side debugging
- .NET CLI for command-line operations

### Common Development Tasks
```bash
# Run the application
dotnet run

# Watch for changes
dotnet watch

# Build for production
dotnet build --configuration Release
```

## 📄 License

[Add your license information here]

## 🤝 Contributing

1. Fork the Project
2. Create your Feature Branch
3. Commit your Changes
4. Push to the Branch
5. Open a Pull Request

## ✍️ Authors

[Add author information here]

## 🙏 Acknowledgments

- Blazor framework team
- TailwindCSS community
- Bootstrap team