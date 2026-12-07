# Cucumber Testing with Finos.CucumberTestingSteps

This project has been enhanced to support BDD (Behavior-Driven Development) testing using Cucumber with SpecFlow and the Finos.CucumberTestingSteps NuGet package.

## Overview

**Finos.CucumberTestingSteps** provides a library of reusable Cucumber step definitions that eliminate boilerplate when writing BDD tests. Instead of writing custom step definitions for common operations (calling methods, asserting on properties, etc.), you use the pre-built generic steps.

## Architecture

### Key Components

- **SpecFlow**: BDD framework that parses Gherkin feature files and executes scenarios
- **NUnit**: Test framework for running SpecFlow scenarios  
- **Finos.CucumberTestingSteps**: Library of pre-built, language-agnostic step definitions

### How It Works

1. **Feature Files** (`Features/*.feature`): Define test scenarios in Gherkin syntax
2. **Step Definitions** (`StepDefinitions/*.cs`): Map Gherkin steps to C# code
3. **Props World**: Shared dictionary (`Props`) stores objects across steps, accessible via `{varName}` syntax
4. **Generic Steps**: Built-in steps from Finos.CucumberTestingSteps handle common operations

## Usage Examples

### Writing a Feature File

```gherkin
Feature: IntentResolution
  Scenario: IntentResolution properties match constructor parameters
    Given "appMetadata" is an AppMetadata with appId "testapp"
    And "resolution" is an IntentResolution with appId "testapp", intent "ViewChart", and version "1.0.0"
    Then "{resolution.Source.AppId}" is "testapp"
    And "{resolution.Intent}" is "ViewChart"
    And "{resolution.Version}" is "1.0.0"
```

### How the Props World Works

- Objects created in `Given` steps are stored in the Props dictionary
- Reference them in steps using `{varName}` syntax
- Access nested properties with dot notation: `{object.Property.NestedProperty}`
- The step definitions automatically resolve these paths using reflection

### Creating Step Definitions

```csharp
[Binding]
public class MyStepDefinitions
{
    private readonly ScenarioContext _scenarioContext;

    private Dictionary<string, object?> Props
    {
        get
        {
            if (!_scenarioContext.TryGetValue("props", out var props))
            {
                props = new Dictionary<string, object?>();
                _scenarioContext["props"] = props;
            }
            return (Dictionary<string, object?>)props;
        }
    }

    // Create objects in Given steps
    [Given(@"""([^""]*)"" is an AppMetadata with appId ""([^""]*)""")]
    public void GivenAppMetadataWithAppId(string varName, string appId)
    {
        var appMetadata = new AppMetadata(appId);
        Props[varName] = appMetadata;
    }

    // Assert on properties
    [Then(@"""([^""]*)"" is ""([^""]*)""")]
    public void ThenPropertyIs(string propPath, string expectedValue)
    {
        var obj = ResolvePropertyPath(propPath);
        NUnit.Framework.Assert.That(obj?.ToString(), Is.EqualTo(expectedValue));
    }
}
```

## Finos.CucumberTestingSteps Built-in Steps

The package provides reusable steps for:

### Variables
- `Given "key" is "value"` - Store values in props
- `When I refer to "{from}" as "to"` - Alias props
- Support for `{null}`, `{true}`, `{false}`, `{42}` literals

### Assertions  
- `Then "{x}" is "value"` - String equality
- `Then "{x}" is null` - Null checks
- `Then "{x}" contains "substring"` - Substring matching
- `Then "{x}" should be greater than "y"` - Numeric comparisons

### Method Calls
- `When I call "{fn}"` - Call no-arg function
- `When I call "{obj}" with "{method}"` - Call method on object
- `When I call "{obj}" with "{method}" using argument "{p1}"` - Method with args
- `When I call "{obj}" with "{method}" as "jobName"` - Background jobs

### Arrays & Objects
- `Then "{x}" is an array of objects with the following contents` - Array matching
- `Then "{x}" is an object with the following contents` - Object field matching

## Migration Guide: xUnit → Cucumber

### Step 1: Analyze Your xUnit Test

```csharp
// Before: xUnit test
public class IntentResolutionTests
{
    [Fact]
    public void IntentResolution_PropertiesMatchParams()
    {
        IAppMetadata appMetadata = new AppMetadata("appid");
        IntentResolution resolution = new MockIntentResolution(appMetadata, "intent", "version");
        Assert.Same(appMetadata, resolution.Source);
        Assert.Same("intent", resolution.Intent);
        Assert.Same("version", resolution.Version);
    }
}
```

### Step 2: Create Feature File

```gherkin
# After: Cucumber feature
Feature: IntentResolution
  Scenario: IntentResolution properties match constructor parameters
    Given "appMetadata" is an AppMetadata with appId "appid"
    And "resolution" is an IntentResolution with appId "appid", intent "intent", and version "version"
    Then "{resolution.Source.AppId}" is "appid"
    And "{resolution.Intent}" is "intent"
    And "{resolution.Version}" is "version"
```

### Step 3: Add Step Definitions

Add steps to `StepDefinitions/Fdc3StepDefinitions.cs` to support the given/when/then syntax.

## Benefits

✅ **Reusable Steps**: Share the same step definitions across projects  
✅ **Living Documentation**: Feature files serve as executable specifications  
✅ **Language Agnostic**: Run the same `.feature` files in TypeScript, Java, Go, C#  
✅ **Less Boilerplate**: Generic steps handle common operations  
✅ **Better Maintenance**: Steps are defined once, used many times  

## File Structure

```
src/Tests/Finos.Fdc3.Tests/
├── Features/
│   ├── IntentResolution.feature          # Gherkin scenarios
│   └── *.feature                          # More feature files
├── StepDefinitions/
│   ├── Fdc3StepDefinitions.cs             # Domain-specific steps
│   └── Hooks.cs                           # Setup/teardown hooks
├── specflow.json                          # SpecFlow configuration
└── [Existing xUnit tests...]              # Maintained for now
```

## Running Tests

```bash
# Run all tests (includes both xUnit and SpecFlow)
dotnet test

# Run only SpecFlow scenarios
dotnet test -- --filter "Category=SpecFlow"
```

## Configuration

### specflow.json

Controls SpecFlow behavior:
- `language.feature`: Gherkin language (default: en)
- `stepAssemblyName`: Assembly containing step definitions
- `unitTestProvider`: Test framework (nunit for NUnit, xunit for xUnit)

## Next Steps

1. **Review existing xUnit tests** and prioritize which to migrate
2. **Create feature files** for each test class
3. **Implement domain-specific steps** in `Fdc3StepDefinitions.cs`
4. **Run SpecFlow tests** via NUnit runner
5. **Remove legacy xUnit tests** as features are converted
