/*
 * SPDX-License-Identifier: Apache-2.0
 * Copyright FINOS FDC3 contributors - see NOTICE file
 */

using NUnit.Framework;
using TechTalk.SpecFlow;
using System.Reflection;
using Finos.Fdc3.Context;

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

    [Then(@"creating an AppIntent with null intent should throw ArgumentNullException")]
    public void ThenCreatingAppIntentWithNullIntentThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => new AppIntent(null!, new[] { new AppMetadata("testapp") }));
    }

    [Then(@"creating an AppIntent with null apps should throw ArgumentNullException")]
    public void ThenCreatingAppIntentWithNullAppsThrows()
    {
        var metadata = new IntentMetadata("ViewChart", "View Chart");
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => new AppIntent(metadata, null!));
    }

    [Then(@"creating an Icon with null src should throw ArgumentNullException")]
    public void ThenCreatingIconWithNullSrcThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => new Icon(null!));
    }

    [Then(@"creating an Image with null src should throw ArgumentNullException")]
    public void ThenCreatingImageWithNullSrcThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => new Image(null!));
    }

    [Then(@"creating an IntentMetadata with null name should throw ArgumentNullException")]
    public void ThenCreatingIntentMetadataWithNullNameThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => new IntentMetadata(null!));
    }

    [Then(@"creating an ImplementationMetadata with null fdc3Version should throw ArgumentNullException")]
    public void ThenCreatingImplementationMetadataWithNullFdc3VersionThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => 
            new ImplementationMetadata(null!, "provider", "version", new OptionalDesktopAgentFeatures(), new AppMetadata("app")));
    }

    [Then(@"creating an ImplementationMetadata with null provider should throw ArgumentNullException")]
    public void ThenCreatingImplementationMetadataWithNullProviderThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => 
            new ImplementationMetadata("2.0", null!, "version", new OptionalDesktopAgentFeatures(), new AppMetadata("app")));
    }

    [Then(@"creating an ImplementationMetadata with null providerVersion should throw ArgumentNullException")]
    public void ThenCreatingImplementationMetadataWithNullProviderVersionThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => 
            new ImplementationMetadata("2.0", "provider", null!, new OptionalDesktopAgentFeatures(), new AppMetadata("app")));
    }

    [Then(@"creating an ImplementationMetadata with null optionalFeatures should throw ArgumentNullException")]
    public void ThenCreatingImplementationMetadataWithNullOptionalFeaturesThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => 
            new ImplementationMetadata("2.0", "provider", "version", null!, new AppMetadata("app")));
    }

    [Then(@"creating an ImplementationMetadata with null appMetadata should throw ArgumentNullException")]
    public void ThenCreatingImplementationMetadataWithNullAppMetadataThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => 
            new ImplementationMetadata("2.0", "provider", "version", new OptionalDesktopAgentFeatures(), null!));
    }

    [Then(@"creating a DetachedSignature with null protected should throw ArgumentNullException")]
    public void ThenCreatingDetachedSignatureWithNullProtectedThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => new DetachedSignature(null!, "sig"));
    }

    [Then(@"creating a DetachedSignature with null signature should throw ArgumentNullException")]
    public void ThenCreatingDetachedSignatureWithNullSignatureThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => new DetachedSignature("header", null!));
    }

    [Then(@"a DetachedSignature should have read-only properties")]
    public void ThenDetachedSignatureShouldHaveReadOnlyProperties()
    {
        var sig = new DetachedSignature("header", "sig");
        var protectedProp = typeof(DetachedSignature).GetProperty("Protected");
        var signatureProp = typeof(DetachedSignature).GetProperty("Signature");
        
        NUnit.Framework.Assert.That(protectedProp?.CanWrite, Is.False);
        NUnit.Framework.Assert.That(signatureProp?.CanWrite, Is.False);
    }

    [Then(@"creating a ContextWithMetadata with null context should throw ArgumentNullException")]
    public void ThenCreatingContextWithMetadataWithNullContextThrows()
    {
        var appId = new AppIdentifier("testapp");
        var metadata = new ContextMetadata(appId, DateTime.UtcNow, Guid.NewGuid().ToString());
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => new ContextWithMetadata(null!, metadata));
    }

    [Then(@"creating a ContextWithMetadata with null metadata should throw ArgumentNullException")]
    public void ThenCreatingContextWithMetadataWithNullMetadataThrows()
    {
        var contact = new Contact(new ContactID { Email = "test@example.com" }, "Test");
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => new ContextWithMetadata(contact, null!));
    }

    [Then(@"ContextWithMetadata should implement IContextWithMetadata")]
    public void ThenContextWithMetadataShouldImplementInterface()
    {
        var interfaces = typeof(ContextWithMetadata).GetInterfaces();
        var hasInterface = interfaces.Any(i => i.Name == "IContextWithMetadata");
        NUnit.Framework.Assert.That(hasInterface, Is.True);
    }

    [Then(@"ContextWithMetadata should have read-only properties")]
    public void ThenContextWithMetadataShouldHaveReadOnlyProperties()
    {
        var contextProp = typeof(ContextWithMetadata).GetProperty("Context");
        var metadataProp = typeof(ContextWithMetadata).GetProperty("Metadata");
        
        NUnit.Framework.Assert.That(contextProp?.CanWrite, Is.False);
        NUnit.Framework.Assert.That(metadataProp?.CanWrite, Is.False);
    }

    // Error constants verification steps
    [Then(@"OpenError\.([A-Za-z]+) is ""([^""]*)""")]
    public void ThenOpenErrorConstantIs(string constantName, string expectedValue)
    {
        var value = typeof(OpenError).GetProperty(constantName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null);
        NUnit.Framework.Assert.That(value?.ToString(), Is.EqualTo(expectedValue));
    }

    [Then(@"ResolveError\.([A-Za-z]+) is ""([^""]*)""")]
    public void ThenResolveErrorConstantIs(string constantName, string expectedValue)
    {
        var value = typeof(ResolveError).GetProperty(constantName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null);
        NUnit.Framework.Assert.That(value?.ToString(), Is.EqualTo(expectedValue));
    }

    [Then(@"ResultError\.([A-Za-z]+) is ""([^""]*)""")]
    public void ThenResultErrorConstantIs(string constantName, string expectedValue)
    {
        var value = typeof(ResultError).GetProperty(constantName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null);
        NUnit.Framework.Assert.That(value?.ToString(), Is.EqualTo(expectedValue));
    }

    [Then(@"ChannelError\.([A-Za-z]+) is ""([^""]*)""")]
    public void ThenChannelErrorConstantIs(string constantName, string expectedValue)
    {
        var value = typeof(ChannelError).GetProperty(constantName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null);
        NUnit.Framework.Assert.That(value?.ToString(), Is.EqualTo(expectedValue));
    }

    [Then(@"CloseError\.([A-Za-z]+) is ""([^""]*)""")]
    public void ThenCloseErrorConstantIs(string constantName, string expectedValue)
    {
        var value = typeof(CloseError).GetProperty(constantName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null);
        NUnit.Framework.Assert.That(value?.ToString(), Is.EqualTo(expectedValue));
    }

    // Icon/Image creation steps
    [Given(@"""([^""]*)"" is an Icon with src ""([^""]*)""")]
    public void GivenIconWithSrc(string varName, string src)
    {
        var icon = new Icon(src);
        Props[varName] = icon;
    }

    [Given(@"""([^""]*)"" is an Icon with src ""([^""]*)"" and size ""([^""]*)""")]
    public void GivenIconWithSrcAndSize(string varName, string src, string size)
    {
        var icon = new Icon(src, size);
        Props[varName] = icon;
    }

    [Given(@"""([^""]*)"" is an Image with src ""([^""]*)""")]
    public void GivenImageWithSrc(string varName, string src)
    {
        var image = new Image(src);
        Props[varName] = image;
    }

    [Given(@"""([^""]*)"" is an Image with src ""([^""]*)"" and size ""([^""]*)""")]
    public void GivenImageWithSrcAndSize(string varName, string src, string size)
    {
        var image = new Image(src, size);
        Props[varName] = image;
    }

    // IntentMetadata creation steps
    [Given(@"""([^""]*)"" is an IntentMetadata with name ""([^""]*)""")]
    public void GivenIntentMetadataWithName(string varName, string name)
    {
        var metadata = new IntentMetadata(name);
        Props[varName] = metadata;
    }

    [Given(@"""([^""]*)"" is an IntentMetadata with name ""([^""]*)"" and displayName ""([^""]*)""")]
    public void GivenIntentMetadataWithNameAndDisplayName(string varName, string name, string displayName)
    {
        var metadata = new IntentMetadata(name, displayName);
        Props[varName] = metadata;
    }

    // DisplayMetadata creation steps
    [Given(@"""([^""]*)"" is a DisplayMetadata with no parameters")]
    public void GivenDisplayMetadataWithNoParameters(string varName)
    {
        var metadata = new DisplayMetadata();
        Props[varName] = metadata;
    }

    [Given(@"""([^""]*)"" is a DisplayMetadata with name ""([^""]*)"" and color ""([^""]*)"" and glyph ""([^""]*)""")]
    public void GivenDisplayMetadataWithNameColorAndGlyph(string varName, string name, string color, string glyph)
    {
        var metadata = new DisplayMetadata(name, color, glyph);
        Props[varName] = metadata;
    }

    // ImplementationMetadata creation steps
    [Given(@"""([^""]*)"" is an ImplementationMetadata with fdc3Version ""([^""]*)"" and provider ""([^""]*)"" and providerVersion ""([^""]*)"" and appId ""([^""]*)""")]
    public void GivenImplementationMetadataWithParameters(string varName, string fdc3Version, string provider, string providerVersion, string appId)
    {
        var appMetadata = new AppMetadata(appId);
        var features = new OptionalDesktopAgentFeatures();
        var metadata = new ImplementationMetadata(fdc3Version, provider, providerVersion, features, appMetadata);
        Props[varName] = metadata;
    }

    // DetachedSignature creation steps
    [Given(@"""([^""]*)"" is a DetachedSignature with protected ""([^""]*)"" and signature ""([^""]*)""")]
    public void GivenDetachedSignatureWithProtectedAndSignature(string varName, string protectedHeader, string signature)
    {
        var sig = new DetachedSignature(protectedHeader, signature);
        Props[varName] = sig;
    }

    // ContextMetadata creation steps
    [Given(@"""([^""]*)"" is a ContextMetadata with appId ""([^""]*)""")]
    public void GivenContextMetadataWithAppId(string varName, string appId)
    {
        var appId_obj = new AppIdentifier(appId);
        var metadata = new ContextMetadata(appId_obj, DateTime.UtcNow, Guid.NewGuid().ToString());
        Props[varName] = metadata;
    }

    [Given(@"""([^""]*)"" is a ContextMetadata with appId ""([^""]*)"" and signature ""([^""]*)""")]
    public void GivenContextMetadataWithAppIdAndSignature(string varName, string appId, string signaturePath)
    {
        var appId_obj = new AppIdentifier(appId);
        var signature = ResolvePropertyPath(signaturePath);
        var metadata = new ContextMetadata(appId_obj, DateTime.UtcNow, Guid.NewGuid().ToString(), signature: signature as IDetachedSignature);
        Props[varName] = metadata;
    }

    // ContextWithMetadata creation steps
    [Given(@"""([^""]*)"" is a ContextWithMetadata with metadata ""([^""]*)""")]
    public void GivenContextWithMetadataWithMetadata(string varName, string metadataPath)
    {
        var metadata = ResolvePropertyPath(metadataPath) as IContextMetadata;
        var contact = new Contact(new ContactID { Email = "test@example.com" }, "Test Contact");
        var wrapper = new ContextWithMetadata(contact, metadata!);
        Props[varName] = wrapper;
    }

    // AppIntent creation steps
    [Given(@"""([^""]*)"" is an AppIntent with intent ""([^""]*)"" and apps ""([^""]*)""")]
    public void GivenAppIntentWithIntentAndApps(string varName, string intentPath, string appsPath)
    {
        var intent = ResolvePropertyPath(intentPath);
        var apps = ResolvePropertyPath(appsPath);
        
        if (intent is IIntentMetadata intentMetadata && apps is IAppMetadata[] appArray)
        {
            var appIntent = new AppIntent(intentMetadata, appArray);
            Props[varName] = appIntent;
        }
        else
        {
            throw new InvalidOperationException($"Invalid intent or apps: {intentPath}, {appsPath}");
        }
    }

    // Array creation steps
    [Given(@"""([^""]*)"" is an array containing an AppMetadata with appId ""([^""]*)""")]
    public void GivenArrayWithAppMetadata(string varName, string appId)
    {
        var appMetadata = new AppMetadata(appId);
        Props[varName] = new[] { appMetadata };
    }

    [Then(@"the number of apps in ""([^""]*)"" is ([0-9]+)")]
    public void ThenNumberOfAppsIs(string arrPath, int expectedCount)
    {
        var arr = ResolvePropertyPath(arrPath);
        if (arr is IAppMetadata[] appArray)
        {
            NUnit.Framework.Assert.That(appArray.Length, Is.EqualTo(expectedCount));
        }
        else
        {
            throw new InvalidOperationException($"Expected array at {arrPath}");
        }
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



