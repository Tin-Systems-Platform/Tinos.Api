# Getting started with Tinos.Api

This guide will help you get started with Tinos.Api. It provides step-by-step instructions for setting up your development environment, installing the necessary dependencies, and creating your first application using Tinos.Api.

## Prerequisites

Before you begin, ensure that you have the following installed:

- **.NET SDK 10.0 or later**
- **A code editor**, such as Visual Studio or Visual Studio Code
- **Basic C# knowledge** and familiarity with .NET development

### Additional requirements for OS development

If you intend to build an operating system using Tinos.Api, you will also need:

- **Cosmos User Kit** for developing Cosmos-based operating systems.


## Adding Tinos.Api to your project

The following sections explain how to add Tinos.Api to your project. Several methods are available, but using the NuGet package is the recommended approach.

### Using the NuGet package (Recommended)

Tinos.Api is available through NuGet. To install the common package, run the following command in your project directory:

```bash
dotnet add package Tinos.Api.Common
```

This package contains the common APIs shared across supported languages and projects.

### Using a Git submodule (Not recommended)

You can add the Tinos.Api repository as a Git submodule by running:

```bash
git submodule add https://github.com/Tin-Systems-Platform/Tinos.Api
```

### Cloning outside your project (Not recommended)

Alternatively, you can clone the Tinos.Api repository separately:

```bash
git clone https://github.com/Tin-Systems-Platform/Tinos.Api
```

### Adding a project reference (Not recommended)

After obtaining the repository, you can reference the relevant Tinos.Api project from your own project.

Open your project's `.csproj` file and add the following inside an `<ItemGroup>`:

```xml
<ProjectReference Include="path/to/Tinos.Api.Common.csproj" />
```


## Graphics widgets

Widgets implement `IWidget` for drawing and the existing position and size properties.
The built-in `ButtonWidget`, `Label`, and `TextBox` also implement `IBoundedWidget`,
which exposes those values together through `WidgetBounds`. Interactive widgets expose
input handling through optional `IWidgetMouseInputHandler` and `IWidgetKeyInputHandler`
interfaces, so callers can route input without depending on a specific widget type.

## Composing widgets

Use `WidgetContainer` to group widgets and route their mouse and keyboard input.
The container exposes child management through `Add`, `Remove`, and `Clear`, and
applies anchor-based layout behavior when a parent is resized.

```csharp
var panel = new WidgetContainer
{
    X = 10,
    Y = 40,
    Width = 200,
    Height = 120
};

var submit = new ButtonWidget
{
    X = 10,
    Y = 10,
    Width = 100,
    Height = 30,
    Text = "Submit"
};

panel.Add(submit);
```

Use `ScrollableWidgetContainer` when child content can exceed the available viewport.
It exposes `ScrollOffset`, `ContentHeight`, and `ClampScrollOffset()` for vertical
scrolling.

Windows can preserve existing `IWindowContent` implementations while also managing
widgets directly:

```csharp
var window = new Window(50, 50, 320, 240, "Example");
window.AddWidget(panel);
```