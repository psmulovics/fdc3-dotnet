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

    // InstanceMetadata creation steps
    [Given(@"""([^""]*)"" is an empty InstanceMetadata")]
    public void GivenEmptyInstanceMetadata(string varName)
    {
        var metadata = new InstanceMetadata();
        Props[varName] = metadata;
    }

    [Given(@"""([^""]*)"" is an InstanceMetadata with dictionary containing windowId ""([^""]*)"" and processId (\d+)")]
    public void GivenInstanceMetadataWithDictionary(string varName, string windowId, int processId)
    {
        var dict = new Dictionary<string, object>
        {
            { "windowId", windowId },
            { "processId", processId }
        };
        var metadata = new InstanceMetadata(dict);
        Props[varName] = metadata;
    }

    [Given(@"""([^""]*)"" is an InstanceMetadata with null")]
    public void GivenInstanceMetadataWithNull(string varName)
    {
        var metadata = new InstanceMetadata(null);
        Props[varName] = metadata;
    }

    [Given(@"""([^""]*)"" is an InstanceMetadata with mixed types")]
    public void GivenInstanceMetadataWithMixedTypes(string varName)
    {
        var dict = new Dictionary<string, object>
        {
            { "stringValue", "test" },
            { "intValue", 42 },
            { "doubleValue", 3.14 },
            { "boolValue", true }
        };
        var metadata = new InstanceMetadata(dict);
        Props[varName] = metadata;
    }

    [When(@"I add windowId ""([^""]*)"" to metadata")]
    public void WhenIAddWindowIdToMetadata(string windowId)
    {
        var metadata = Props["metadata"] as IInstanceMetadata;
        if (metadata != null)
        {
            metadata["windowId"] = windowId;
        }
    }

    [When(@"I add processId (\d+) to metadata")]
    public void WhenIAddProcessIdToMetadata(int processId)
    {
        var metadata = Props["metadata"] as IInstanceMetadata;
        if (metadata != null)
        {
            metadata["processId"] = processId;
        }
    }

    [When(@"I remove processId from metadata")]
    public void WhenIRemoveProcessIdFromMetadata()
    {
        var metadata = Props["metadata"] as IInstanceMetadata;
        if (metadata != null)
        {
            metadata.Remove("processId");
        }
    }

    [Then(@"""([^""]*)"" should have count (\d+)")]
    public void ThenShouldHaveCount(string varPath, int expectedCount)
    {
        var metadata = ResolvePropertyPath(varPath) as IInstanceMetadata;
        NUnit.Framework.Assert.That(metadata?.Count, Is.EqualTo(expectedCount));
    }

    [Then(@"InstanceMetadata implements IDictionary<string, object>")]
    public void ThenInstanceMetadataImplementsIDictionary()
    {
        var interfaces = typeof(InstanceMetadata).GetInterfaces();
        var hasInterface = interfaces.Any(i => i.Name == "IDictionary`2" && 
            i.GetGenericArguments()[0] == typeof(string) && 
            i.GetGenericArguments()[1] == typeof(object));
        NUnit.Framework.Assert.That(hasInterface, Is.True);
    }

    [Then(@"""([^""]*)"" should contain key windowId")]
    public void ThenShouldContainKeyWindowId(string varPath)
    {
        var metadata = ResolvePropertyPath(varPath) as IInstanceMetadata;
        NUnit.Framework.Assert.That(metadata?.ContainsKey("windowId"), Is.True);
    }

    [Then(@"""([^""]*)"" should not contain key processId")]
    public void ThenShouldNotContainKeyProcessId(string varPath)
    {
        var metadata = ResolvePropertyPath(varPath) as IInstanceMetadata;
        NUnit.Framework.Assert.That(metadata?.ContainsKey("processId"), Is.False);
    }

    // Fdc3Event creation steps
    [Given(@"""([^""]*)"" is a Fdc3ChannelChangedEventDetails with currentChannelId ""([^""]*)""")]
    public void GivenFdc3ChannelChangedEventDetailsWithChannelId(string varName, string channelId)
    {
        var details = new Fdc3ChannelChangedEventDetails(channelId);
        Props[varName] = details;
    }

    [Given(@"""([^""]*)"" is a Fdc3ChannelChangedEventDetails with currentChannelId null")]
    public void GivenFdc3ChannelChangedEventDetailsWithNullChannelId(string varName)
    {
        var details = new Fdc3ChannelChangedEventDetails(null);
        Props[varName] = details;
    }

    [Given(@"""([^""]*)"" is an Fdc3Event with type ""([^""]*)"" and details ""([^""]*)""")]
    public void GivenFdc3EventWithTypeAndDetails(string varName, string type, string detailsPath)
    {
        var details = ResolvePropertyPath(detailsPath);
        var fdc3Event = new Fdc3Event(type, details);
        Props[varName] = fdc3Event;
    }

    [Given(@"""([^""]*)"" is an Fdc3Event with type ""([^""]*)"" and null details")]
    public void GivenFdc3EventWithTypeAndNullDetails(string varName, string type)
    {
        var fdc3Event = new Fdc3Event(type, null);
        Props[varName] = fdc3Event;
    }

    [Given(@"""([^""]*)"" is an Fdc3ChannelChangedEvent with currentChannelId ""([^""]*)""")]
    public void GivenFdc3ChannelChangedEventWithChannelId(string varName, string channelId)
    {
        var fdc3Event = new Fdc3ChannelChangedEvent(channelId);
        Props[varName] = fdc3Event;
    }

    [Given(@"""([^""]*)"" is an Fdc3ChannelChangedEvent with currentChannelId null")]
    public void GivenFdc3ChannelChangedEventWithNullChannelId(string varName)
    {
        var fdc3Event = new Fdc3ChannelChangedEvent(null);
        Props[varName] = fdc3Event;
    }

    [Given(@"""([^""]*)"" is a Fdc3PrivateChannelEventDetails with contextType ""([^""]*)""")]
    public void GivenFdc3PrivateChannelEventDetailsWithContextType(string varName, string contextType)
    {
        var details = new Fdc3PrivateChannelEventDetails(contextType);
        Props[varName] = details;
    }

    [Given(@"""([^""]*)"" is a Fdc3PrivateChannelEventDetails with contextType null")]
    public void GivenFdc3PrivateChannelEventDetailsWithNullContextType(string varName)
    {
        var details = new Fdc3PrivateChannelEventDetails(null);
        Props[varName] = details;
    }

    [Given(@"""([^""]*)"" is a Fdc3PrivateChannelAddContextListenerEvent with contextType ""([^""]*)""")]
    public void GivenFdc3PrivateChannelAddContextListenerEvent(string varName, string contextType)
    {
        var fdc3Event = new Fdc3PrivateChannelAddContextListenerEvent(contextType);
        Props[varName] = fdc3Event;
    }

    [Given(@"""([^""]*)"" is a Fdc3PrivateChannelUnsubscribeListenerEvent with contextType ""([^""]*)""")]
    public void GivenFdc3PrivateChannelUnsubscribeListenerEvent(string varName, string contextType)
    {
        var fdc3Event = new Fdc3PrivateChannelUnsubscribeListenerEvent(contextType);
        Props[varName] = fdc3Event;
    }

    [Given(@"""([^""]*)"" is a Fdc3PrivateChannelDisconnectEvent")]
    public void GivenFdc3PrivateChannelDisconnectEvent(string varName)
    {
        var fdc3Event = new Fdc3PrivateChanneDisconnectEvent();
        Props[varName] = fdc3Event;
    }

    [Given(@"""([^""]*)"" is a Fdc3ContextClearedEvent with channelId ""([^""]*)"" and contextType ""([^""]*)""")]
    public void GivenFdc3ContextClearedEventWithParameters(string varName, string channelId, string contextType)
    {
        var fdc3Event = new Fdc3ContextClearedEvent(channelId, contextType);
        Props[varName] = fdc3Event;
    }

    [Given(@"""([^""]*)"" is a Fdc3ContextClearedEvent without parameters")]
    public void GivenFdc3ContextClearedEventWithoutParameters(string varName)
    {
        var fdc3Event = new Fdc3ContextClearedEvent();
        Props[varName] = fdc3Event;
    }

    [Then(@"Fdc3EventType\.UserChannelChanged is ""([^""]*)""")]
    public void ThenFdc3EventTypeUserChannelChangedIs(string expectedValue)
    {
        NUnit.Framework.Assert.That(Fdc3EventType.UserChannelChanged, Is.EqualTo(expectedValue));
    }

    [Then(@"Fdc3EventType\.ContextCleared is ""([^""]*)""")]
    public void ThenFdc3EventTypeContextClearedIs(string expectedValue)
    {
        NUnit.Framework.Assert.That(Fdc3EventType.ContextCleared, Is.EqualTo(expectedValue));
    }

    [Then(@"""([^""]*)"" equals Fdc3EventType\.([A-Za-z]+)")]
    public void ThenPropertyEqualsFdc3EventTypeConstant(string varPath, string constantName)
    {
        var value = ResolvePropertyPath(varPath);
        var constant = typeof(Fdc3EventType).GetProperty(constantName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null);
        NUnit.Framework.Assert.That(value?.ToString(), Is.EqualTo(constant?.ToString()));
    }

    [Then(@"""([^""]*)"" equals Fdc3PrivateChannelEventType\.([A-Za-z]+)")]
    public void ThenPropertyEqualsFdc3PrivateChannelEventTypeConstant(string varPath, string constantName)
    {
        var value = ResolvePropertyPath(varPath);
        var constant = typeof(Fdc3PrivateChannelEventType).GetProperty(constantName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null);
        NUnit.Framework.Assert.That(value?.ToString(), Is.EqualTo(constant?.ToString()));
    }

    // IChannel test steps
    private class MockChannel : IChannel
    {
        public bool AddContextListenerInvoked = false;

        public string Id => throw new NotImplementedException();
        public ChannelType Type => throw new NotImplementedException();
        public IDisplayMetadata? DisplayMetadata => throw new NotImplementedException();

        public Task<IListener> AddContextListener<T>(string? contextType, ContextHandler<T> handler) where T : IContext
        {
            this.AddContextListenerInvoked = true;
#pragma warning disable CS8603
            return null;
#pragma warning restore CS8603
        }

        public Task Broadcast(IContext context, IAppProvidableContextMetadata? metadata = null) => throw new NotImplementedException();
        public Task<IContext?> GetCurrentContext(string? contextType) => throw new NotImplementedException();
        public Task<IContextWithMetadata?> GetCurrentContextWithMetadata(string? contextType) => throw new NotImplementedException();
        public Task ClearContext(string? contextType = null) => throw new NotImplementedException();
        public Task<IListener> AddEventListener(string? eventType, Fdc3EventHandler handler) => throw new NotImplementedException();
    }

    [Given(@"I have a MockChannel")]
    public void GivenIHaveAMockChannel()
    {
        var channel = new MockChannel();
        Props["channel"] = channel;
    }

    [When(@"I add a null context listener to the channel")]
    public void WhenIAddNullContextListenerToChannel()
    {
        var channel = Props["channel"] as MockChannel;
        if (channel != null)
        {
#pragma warning disable CS0618
#pragma warning disable CS8625
            channel.AddContextListener<IContext>(null);
#pragma warning restore CS8625
#pragma warning restore CS0618
        }
    }

    [Then(@"the channel should have invoked AddContextListener")]
    public void ThenChannelShouldHaveInvokedAddContextListener()
    {
        var channel = Props["channel"] as MockChannel;
        NUnit.Framework.Assert.That(channel?.AddContextListenerInvoked, Is.True);
    }

    // Contact creation steps
    [Given(@"""([^""]*)"" is a ContactID with email ""([^""]*)"" and FDS_ID ""([^""]*)""")]
    public void GivenContactIDWithEmailAndFdsId(string varName, string email, string fdsId)
    {
        var contactId = new ContactID { Email = email, FDS_ID = fdsId };
        Props[varName] = contactId;
    }

    [Given(@"""([^""]*)"" is a Contact with contactId ""([^""]*)"" and name ""([^""]*)""")]
    public void GivenContactWithIdAndName(string varName, string contactIdPath, string name)
    {
        var contactId = ResolvePropertyPath(contactIdPath) as ContactID;
        var contact = new Contact(contactId!, name);
        Props[varName] = contact;
    }

    // Instrument creation steps
    [Given(@"""([^""]*)"" is an InstrumentID with ticker ""([^""]*)""")]
    public void GivenInstrumentIDWithTicker(string varName, string ticker)
    {
        var instId = new InstrumentID { Ticker = ticker };
        Props[varName] = instId;
    }

    [Given(@"""([^""]*)"" is an Instrument with instrumentId ""([^""]*)""")]
    public void GivenInstrumentWithId(string varName, string instIdPath)
    {
        var instId = ResolvePropertyPath(instIdPath) as InstrumentID;
        var instrument = new Instrument(instId!);
        Props[varName] = instrument;
    }

    // ContextType creation steps
    [Given(@"""([^""]*)"" is ContextType\.Nothing")]
    public void GivenContextTypeNothing(string varName)
    {
        var nothing = ContextType.Nothing;
        Props[varName] = nothing;
    }

    // Country creation steps
    [Given(@"""([^""]*)"" is a CountryID with ISOALPHA2 ""([^""]*)"" and ISOALPHA3 ""([^""]*)""")]
    public void GivenCountryIDWithCodes(string varName, string alpha2, string alpha3)
    {
        var countryId = new CountryID { ISOALPHA2 = alpha2, ISOALPHA3 = alpha3 };
        Props[varName] = countryId;
    }

    [Given(@"""([^""]*)"" is a Country with countryId ""([^""]*)"" and name ""([^""]*)""")]
    public void GivenCountryWithIdAndName(string varName, string countryIdPath, string name)
    {
        var countryId = ResolvePropertyPath(countryIdPath) as CountryID;
        var country = new Country(countryId!, name);
        Props[varName] = country;
    }

    // Currency creation steps
    [Given(@"""([^""]*)"" is a CurrencyID with CURRENCY_ISOCODE ""([^""]*)""")]
    public void GivenCurrencyIDWithCode(string varName, string currencyCode)
    {
        var currencyId = new CurrencyID { CURRENCY_ISOCODE = currencyCode };
        Props[varName] = currencyId;
    }

    [Given(@"""([^""]*)"" is a Currency with currencyId ""([^""]*)"" and name ""([^""]*)""")]
    public void GivenCurrencyWithIdAndName(string varName, string currencyIdPath, string name)
    {
        var currencyId = ResolvePropertyPath(currencyIdPath) as CurrencyID;
        var currency = new Currency(currencyId!, name);
        Props[varName] = currency;
    }

    // Nothing creation steps
    [Given(@"""([^""]*)"" is a Nothing")]
    public void GivenNothing(string varName)
    {
        var nothing = new Nothing();
        Props[varName] = nothing;
    }

    // TimeRange creation steps
    [Given(@"""([^""]*)"" is now in ISO8601 format")]
    public void GivenNowInISO8601Format(string varName)
    {
        var now = DateTime.Now.ToString("o");
        Props[varName] = now;
    }

    [Given(@"""([^""]*)"" is a TimeRange with startTime ""([^""]*)"" and endTime ""([^""]*)"" and name ""([^""]*)""")]
    public void GivenTimeRangeWithTimes(string varName, string startTimePath, string endTimePath, string name)
    {
        var startTime = ResolvePropertyPath(startTimePath)?.ToString();
        var endTime = ResolvePropertyPath(endTimePath)?.ToString();
        var timeRange = new TimeRange(startTime, endTime, null, name);
        Props[varName] = timeRange;
    }

    // TransactionResult creation steps
    [Given(@"""([^""]*)"" is a TransactionResult with status ""([^""]*)"" and context ""([^""]*)"" and message ""([^""]*)""")]
    public void GivenTransactionResultWithStatusContextAndMessage(string varName, string status, string contextPath, string message)
    {
        var context = ResolvePropertyPath(contextPath) as IContext;
        var result = new TransactionResult(status, context!, message);
        Props[varName] = result;
    }

    // ChartStyle constant verification steps
    [Then(@"ChartStyle\.([A-Za-z]+) is ""([^""]*)""")]
    public void ThenChartStyleConstantIs(string constantName, string expectedValue)
    {
        var value = typeof(ChartStyle).GetProperty(constantName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null);
        NUnit.Framework.Assert.That(value?.ToString(), Is.EqualTo(expectedValue));
    }

    // MessageText creation steps
    [Given(@"""([^""]*)"" is a MessageText with textPlain ""([^""]*)"" and textMarkdown ""([^""]*)""")]
    public void GivenMessageTextWithTexts(string varName, string textPlain, string textMarkdown)
    {
        var messageText = new MessageText { TextPlain = textPlain, TextMarkdown = textMarkdown };
        Props[varName] = messageText;
    }

    // Message creation steps
    [Given(@"""([^""]*)"" is a Message with text ""([^""]*)""")]
    public void GivenMessageWithText(string varName, string textPath)
    {
        var text = ResolvePropertyPath(textPath) as MessageText;
        var message = new Message(text);
        Props[varName] = message;
    }

    // InstrumentList creation steps
    [Given(@"""([^""]*)"" is an InstrumentList with instruments containing ""([^""]*)"" and name ""([^""]*)""")]
    public void GivenInstrumentListWithInstruments(string varName, string instrumentPath, string name)
    {
        var instrument = ResolvePropertyPath(instrumentPath) as Instrument;
        var instrumentList = new InstrumentList(new[] { instrument! }, name);
        Props[varName] = instrumentList;
    }

    // AntiReplayClaims creation steps
    [Given(@"""([^""]*)"" is a new GUID")]
    public void GivenNewGUID(string varName)
    {
        var guid = Guid.NewGuid().ToString();
        Props[varName] = guid;
    }

    [Given(@"""([^""]*)"" is an AntiReplayClaims with iat ([0-9]+|-?[0-9]+) and exp ([0-9]+|-?[0-9]+) and jti ""([^""]*)""")]
    public void GivenAntiReplayClaimsWithParameters(string varName, long iat, long exp, string jtiPath)
    {
        var jti = ResolvePropertyPath(jtiPath)?.ToString() ?? "";
        var claims = new AntiReplayClaims(iat, exp, jti);
        Props[varName] = claims;
    }

    [Then(@"creating an AntiReplayClaims with null jti should throw ArgumentNullException")]
    public void ThenCreatingAntiReplayClaimsWithNullJtiThrows()
    {
        NUnit.Framework.Assert.Throws<ArgumentNullException>(() => 
            new AntiReplayClaims(1000000, 2000000, null!));
    }

    [Then(@"AntiReplayClaims should have read-only property ([A-Za-z]+)")]
    public void ThenAntiReplayClaimsHasReadOnlyProperty(string propertyName)
    {
        var prop = typeof(AntiReplayClaims).GetProperty(propertyName);
        NUnit.Framework.Assert.That(prop, Is.Not.Null);
        NUnit.Framework.Assert.That(prop?.CanWrite, Is.False);
    }

    // OrganizationID creation steps
    [Given(@"""([^""]*)"" is an OrganizationID with FDS_ID ""([^""]*)"" and LEI ""([^""]*)"" and PERMID ""([^""]*)""")]
    public void GivenOrganizationIDWithProperties(string varName, string fdsId, string lei, string permid)
    {
        var orgId = new OrganizationID { FDS_ID = fdsId, LEI = lei, PERMID = permid };
        Props[varName] = orgId;
    }

    // Organization creation steps
    [Given(@"""([^""]*)"" is an Organization with orgId ""([^""]*)"" and name ""([^""]*)""")]
    public void GivenOrganizationWithIdAndName(string varName, string orgIdPath, string name)
    {
        var orgId = ResolvePropertyPath(orgIdPath) as OrganizationID;
        var org = new Organization(orgId!, name);
        Props[varName] = org;
    }

    // Valuation creation steps
    [Given(@"""([^""]*)"" is a Valuation with CURRENCY_ISOCODE ""([^""]*)"" and price ([0-9]+) and value ([0-9]+) and expiryTime ""([^""]*)"" and valuationTime ""([^""]*)"" and name ""([^""]*)""")]
    public void GivenValuationWithProperties(string varName, string currencyCode, int price, int value, string expiryTimePath, string valuationTimePath, string name)
    {
        var expiryTime = ResolvePropertyPath(expiryTimePath)?.ToString() ?? "";
        var valuationTime = ResolvePropertyPath(valuationTimePath)?.ToString() ?? "";
        var valuation = new Valuation(currencyCode, price, value, expiryTime, valuationTime, null, name);
        Props[varName] = valuation;
    }

}



