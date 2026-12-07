/*
 * SPDX-License-Identifier: Apache-2.0
 * Copyright FINOS FDC3 contributors - see NOTICE file
 */

using NUnit.Framework;
using TechTalk.SpecFlow;
using System.Reflection;

namespace Finos.Fdc3.Tests.StepDefinitions;

[Binding]
public class Fdc3StepDefinitions
{
    private readonly ScenarioContext _scenarioContext;

    // Props dictionary to store test objects accessible in steps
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

    public Fdc3StepDefinitions(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    [Given(@"props world is initialized")]
    public void GivenPropsWorldIsInitialized()
    {
        // Ensure props dictionary is initialized
        var _ = Props;
    }

    // AppMetadata creation
    [Given(@"""([^""]*)"" is an AppMetadata with appId ""([^""]*)""")]
    public void GivenAppMetadataWithAppId(string varName, string appId)
    {
        var appMetadata = new AppMetadata(appId);
        Props[varName] = appMetadata;
    }

    [Given(@"""([^""]*)"" is an AppMetadata with appId ""([^""]*)"" and name ""([^""]*)"" and version ""([^""]*)""")]
    public void GivenAppMetadataWithAppIdNameAndVersion(string varName, string appId, string name, string version)
    {
        var appMetadata = new AppMetadata(appId, name: name, version: version);
        Props[varName] = appMetadata;
    }

    // AppIdentifier creation
    [Given(@"""([^""]*)"" is an AppIdentifier with appId ""([^""]*)""")]
    public void GivenAppIdentifierWithAppId(string varName, string appId)
    {
        var appIdentifier = new AppIdentifier(appId);
        Props[varName] = appIdentifier;
    }

    [Given(@"""([^""]*)"" is an AppIdentifier with appId ""([^""]*)"" and instanceId ""([^""]*)""")]
    public void GivenAppIdentifierWithAppIdAndInstanceId(string varName, string appId, string instanceId)
    {
        var appIdentifier = new AppIdentifier(appId, instanceId);
        Props[varName] = appIdentifier;
    }

    // IntentResolution creation
    [Given(@"""([^""]*)"" is an IntentResolution with appId ""([^""]*)"" and intent ""([^""]*)""")]
    public void GivenIntentResolutionWithAppIdAndIntent(string varName, string appId, string intent)
    {
        var appMetadata = new AppMetadata(appId);
        var resolution = new MockIntentResolution(appMetadata, intent);
        Props[varName] = resolution;
    }

    [Given(@"""([^""]*)"" is an IntentResolution with appId ""([^""]*)"", intent ""([^""]*)"", and version ""([^""]*)""")]
    public void GivenIntentResolutionWithAppIdIntentAndVersion(string varName, string appId, string intent, string version)
    {
        var appMetadata = new AppMetadata(appId);
        var resolution = new MockIntentResolution(appMetadata, intent, version);
        Props[varName] = resolution;
    }

    // Resolve property paths like "{resolution.Version}" or "{resolution.Source.AppId}"
    private object? ResolvePropertyPath(string path)
    {
        // Remove curly braces if present
        path = path.Trim('{', '}');

        var parts = path.Split('.');
        if (parts.Length == 0 || !Props.ContainsKey(parts[0]))
        {
            return null;
        }

        object? current = Props[parts[0]];
        
        for (int i = 1; i < parts.Length; i++)
        {
            if (current == null)
                return null;

            var property = current.GetType().GetProperty(parts[i], BindingFlags.IgnoreCase | BindingFlags.Public);
            if (property == null)
                return null;

            current = property.GetValue(current);
        }

        return current;
    }

    // Assertion helper steps
    [Then(@"""([^""]*)"" is null")]
    public void ThenIsNull(string propPath)
    {
        var obj = ResolvePropertyPath(propPath);
        NUnit.Framework.Assert.That(obj, Is.Null);
    }

    [Then(@"""([^""]*)"" is not null")]
    public void ThenIsNotNull(string propPath)
    {
        var obj = ResolvePropertyPath(propPath);
        NUnit.Framework.Assert.That(obj, Is.Not.Null);
    }

    [Then(@"""([^""]*)"" is ""([^""]*)""")]
    public void ThenPropertyIs(string propPath, string expectedValue)
    {
        var obj = ResolvePropertyPath(propPath);
        NUnit.Framework.Assert.That(obj?.ToString(), Is.EqualTo(expectedValue));
    }

    // Exception handling steps
    [Then(@"creating an AppMetadata with null appId should throw ArgumentNullException")]
    public void ThenCreatingAppMetadataWithNullAppIdThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => new AppMetadata(null!));
    }

    [Then(@"creating an AppIdentifier with null appId should throw ArgumentNullException")]
    public void ThenCreatingAppIdentifierWithNullAppIdThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => new AppIdentifier(null!));
    }

    [Then(@"creating an IntentResolution with null source should throw ArgumentNullException")]
    public void ThenCreatingIntentResolutionWithNullSourceThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => new MockIntentResolution(null!, "intent"));
    }

    [Then(@"creating an IntentResolution with null intent should throw ArgumentNullException")]
    public void ThenCreatingIntentResolutionWithNullIntentThrows()
    {
        var appMetadata = new AppMetadata("testapp");
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => new MockIntentResolution(appMetadata, null!));
    }

    // Test helper class
    private class MockIntentResolution : IntentResolution
    {
        public MockIntentResolution(IAppMetadata source, string intent, string? version = null)
            : base(source, intent, version)
        {
        }

        public override Task<IIntentResult?> GetResult()
        {
            throw new NotImplementedException();
        }

        public override Task<IContextMetadata> GetResultMetadata()
        {
            return Task.FromResult<IContextMetadata>(
                new ContextMetadata(
                    new AppIdentifier("test-agent"),
                    DateTime.UtcNow,
                    Guid.NewGuid().ToString()));
        }
    }
}



