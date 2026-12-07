/*
 * SPDX-License-Identifier: Apache-2.0
 * Copyright FINOS FDC3 contributors - see NOTICE file
 */

using NUnit.Framework;
using TechTalk.SpecFlow;

namespace Finos.Fdc3.Tests.StepDefinitions;

[Binding]
public class Hooks
{
    [Before]
    public void BeforeScenario()
    {
        // Any pre-scenario setup can go here
    }

    [After]
    public void AfterScenario()
    {
        // Any post-scenario cleanup can go here
    }
}
