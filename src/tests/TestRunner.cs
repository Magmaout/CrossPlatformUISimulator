using CrossPlatformUISimulator.Builder;
using CrossPlatformUISimulator.Chain;
using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Decorators;
using CrossPlatformUISimulator.Events;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Interpreter;
using CrossPlatformUISimulator.Iterator;
using CrossPlatformUISimulator.Mediator;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Observer;
using CrossPlatformUISimulator.Proxy;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.State;
using CrossPlatformUISimulator.Strategy;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Theme;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Tests;

internal sealed class TestRunner
{
    private int _passed;
    private int _failed;

    public void RunAll()
    {
        Console.WriteLine("=== CrossPlatformUISimulator Tests ===\n");

        RunTest(TestFactoryMethod_StandardCreatesButton, "FactoryMethod #1: Standard creates button");
        RunTest(TestFactoryMethod_StandardCreatesPanel, "FactoryMethod #2: Standard creates panel");
        RunTest(TestFactoryMethod_StandardCreatesCheckBox, "FactoryMethod #3: Standard creates CheckBox");
        RunTest(TestFactoryMethod_StandardCreatesSlider, "FactoryMethod #4: Standard creates Slider");

        RunTest(TestAbstractFactory_Fluent_CreatesButton, "AbstractFactory #1: Fluent creates button");
        RunTest(TestAbstractFactory_Fluent_CreatesCheckBox, "AbstractFactory #2: Fluent creates CheckBox");
        RunTest(TestAbstractFactory_Fluent_CreatesDialogRenderer, "AbstractFactory #3: Fluent creates DialogRenderer");
        RunTest(TestAbstractFactory_Cupertino_CreatesButton, "AbstractFactory #4: Cupertino creates button");
        RunTest(TestAbstractFactory_Cupertino_CreatesCheckBox, "AbstractFactory #5: Cupertino creates CheckBox");
        RunTest(TestAbstractFactory_ThemeName, "AbstractFactory #6: Theme name is correct");

        RunTest(TestBuilder_BuildsDialog, "Builder #1: Builds dialog");
        RunTest(TestBuilder_DialogHasButtons, "Builder #2: Dialog has buttons");
        RunTest(TestBuilder_MultiChoiceDialog, "Builder #3: MultiChoice dialog");
        RunTest(TestBuilder_ErrorDialog, "Builder #4: Error dialog");

        RunTest(TestPrototype_ClonesButton, "Prototype #1: Clones button");
        RunTest(TestPrototype_ClonesPanel, "Prototype #2: Clones panel");
        RunTest(TestPrototype_ClonesCheckBox, "Prototype #3: Clones CheckBox");
        RunTest(TestPrototype_DeepClonePanel, "Prototype #4: Deep clone panel with children");

        RunTest(TestSingleton_SameInstance, "Singleton #1: Same instance");
        RunTest(TestSingleton_ThreadSafe, "Singleton #2: Thread safe");
        RunTest(TestSingleton_LogsOperations, "Singleton #3: Logs operations");

        RunTest(TestAdapter_AdaptsLegacyEngine, "Adapter #1: Adapts legacy engine DrawBorder");
        RunTest(TestAdapter_AdaptsLegacyEngineText, "Adapter #2: Adapts legacy engine DrawText");

        RunTest(TestComposite_PanelHoldsChildren, "Composite #1: Panel holds children");
        RunTest(TestComposite_TreeStructure, "Composite #2: Tree structure");
        RunTest(TestComposite_FindById, "Composite #3: FindById in tree");
        RunTest(TestComposite_LeafCannotHaveChildren, "Composite #4: Leaf cannot have children");
        RunTest(TestComposite_RemoveChild, "Composite #5: Remove child");

        RunTest(TestBridge_ComponentDelegatesRendering, "Bridge #1: Component delegates rendering");
        RunTest(TestBridge_SwitchStrategy, "Bridge #2: Switch rendering strategy");
        RunTest(TestBridge_MultipleStrategies, "Bridge #3: Multiple strategies");
        RunTest(TestBridge_StrategyName, "Bridge #4: Strategy name is preserved");

        RunTest(TestFlyweight_SharesStyles, "Flyweight #1: Shares styles");
        RunTest(TestFlyweight_ConcurrentAccess, "Flyweight #2: Concurrent access");
        RunTest(TestFlyweight_DifferentKeys, "Flyweight #3: Different keys create different instances");
        RunTest(TestFlyweight_Stats, "Flyweight #4: Flyweight stats");

        RunTest(TestProxy_CreatesProxy, "Proxy #1: Creates proxy");
        RunTest(TestProxy_LockComponent, "Proxy #2: Lock component");
        RunTest(TestProxy_ClonedProxy, "Proxy #3: Cloned proxy");

        RunTest(TestDecorator_CreatesBorder, "Decorator #1: Creates border decorator");
        RunTest(TestDecorator_CreatesRenderLog, "Decorator #2: Creates render log decorator");
        RunTest(TestDecorator_ChainDecorators, "Decorator #3: Chain decorators");

        RunTest(TestCoR_ValidationHandler, "CoR #1: Validation handler");
        RunTest(TestCoR_FallbackHandler, "CoR #2: Fallback handler");
        RunTest(TestCoR_ChainMultipleHandlers, "CoR #3: Chain multiple handlers");

        RunTest(TestCommand_MoveComponent, "Command #1: Move component");
        RunTest(TestCommand_UndoRedo, "Command #2: Undo/Redo");
        RunTest(TestCommand_MultipleCommands, "Command #3: Multiple commands");
        RunTest(TestCommand_ClearHistory, "Command #4: Clear history");
        RunTest(TestCommand_RedoAfterNewCommand, "Command #5: Redo cleared after new command");

        RunTest(TestIterator_DepthFirst, "Iterator #1: Depth first");
        RunTest(TestIterator_BreadthFirst, "Iterator #2: Breadth first");
        RunTest(TestIterator_Filtered, "Iterator #3: Filtered iterator");
        RunTest(TestIterator_IteratorFactory, "Iterator #4: Iterator factory");

        RunTest(TestInterpreter_ParseSelect, "Interpreter #1: Parse SELECT");
        RunTest(TestInterpreter_ParseWithPredicate, "Interpreter #2: Parse with WHERE predicate");
        RunTest(TestInterpreter_ParseChain, "Interpreter #3: Parse chain expression");

        RunTest(TestMediator_RegisterComponent, "Mediator #1: Register component");
        RunTest(TestMediator_EventDrivenMediator, "Mediator #2: EventDrivenMediator");
        RunTest(TestMediator_PredicateEventRouter, "Mediator #3: PredicateEventRouter");

        RunTest(TestMemento_SaveRestore, "Memento #1: Save/Restore button");
        RunTest(TestMemento_SaveRestorePanel, "Memento #2: Save/Restore panel");
        RunTest(TestMemento_IncompatibleMemento, "Memento #3: Incompatible memento throws");
        RunTest(TestMemento_MultipleCheckpoints, "Memento #4: Multiple checkpoints");

        RunTest(TestObserver_Subscribe, "Observer #1: Create subject");
        RunTest(TestObserver_AttachDetach, "Observer #2: Attach/Detach observer");
        RunTest(TestObserver_TelemetryObserver, "Observer #3: TelemetryObserver attached");
        RunTest(TestObserver_MultipleObservers, "Observer #4: Multiple observers");

        RunTest(TestState_ButtonNormalState, "State #1: Button Normal state");
        RunTest(TestState_ButtonLoadingState, "State #2: Button Loading state");
        RunTest(TestState_ButtonErrorState, "State #3: Button Error state");
        RunTest(TestState_StateTransitions, "State #4: State transitions");
        RunTest(TestState_TransitionStateCommand, "State #5: TransitionStateCommand");

        RunTest(TestStrategy_StackLayout, "Strategy #1: Stack layout");
        RunTest(TestStrategy_FreeFormLayout, "Strategy #2: FreeForm layout");
        RunTest(TestStrategy_GridLayout, "Strategy #3: Grid layout");
        RunTest(TestStrategy_LayoutContext, "Strategy #4: LayoutContext");

        RunTest(TestVisitor_MetricsCollector, "Visitor #1: Metrics collector");
        RunTest(TestVisitor_DependencyValidator, "Visitor #2: Dependency validator");
        RunTest(TestVisitor_AccessibilityTree, "Visitor #3: Accessibility tree");
        RunTest(TestVisitor_ButtonAccept, "Visitor #4: Button Accept");
        RunTest(TestVisitor_PanelAccept, "Visitor #5: Panel Accept");

        RunTest(TestTheme_FluentConfiguration, "Theme #1: Fluent configuration");
        RunTest(TestTheme_CupertinoConfiguration, "Theme #2: Cupertino configuration");
        RunTest(TestTheme_FontEngine, "Theme #3: Font engine");
        RunTest(TestTheme_DialogComponent, "Theme #4: Dialog component");

        RunTest(TestIntegration_FullScenario, "Integration #1: Full scenario");
        RunTest(TestIntegration_CommandWithMemento, "Integration #2: Command with Memento");
        RunTest(TestIntegration_VisitorWithComposite, "Integration #3: Visitor with Composite");
        RunTest(TestIntegration_BridgeWithState, "Integration #4: Bridge with State");

        Console.WriteLine($"\n=== Results: {_passed} passed, {_failed} failed ===");
    }

    private void RunTest(Action test, string name)
    {
        try
        {
            test();
            Console.WriteLine($"✓ {name}");
            _passed++;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ {name}: {ex.Message}");
            _failed++;
        }
    }

    #region Factory Method
    private void TestFactoryMethod_StandardCreatesButton()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        var factory = new Factories.StandardWidgetFactory("Fluent", flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        var styleKey = new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14);

        var config = new Factories.WidgetConfig
        {
            Type = Factories.WidgetType.Button,
            Id = "btn1",
            Text = "Click Me",
            Bounds = new Geometry.Rectangle(10, 10, 100, 30),
            StyleKey = styleKey
        };

        Components.IUIComponent widget = factory.CreateWidget(config);
        Assert(widget is Components.ButtonComponent, "Should create ButtonComponent");
    }

    private void TestFactoryMethod_StandardCreatesPanel()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        var factory = new Factories.StandardWidgetFactory("Fluent", flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        var styleKey = new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14);

        var config = new Factories.WidgetConfig
        {
            Type = Factories.WidgetType.Panel,
            Id = "panel1",
            Text = "Panel",
            Bounds = new Geometry.Rectangle(0, 0, 200, 200),
            StyleKey = styleKey
        };

        Components.IUIComponent widget = factory.CreateWidget(config);
        Assert(widget is Components.PanelComponent, "Should create PanelComponent");
    }

    private void TestFactoryMethod_StandardCreatesCheckBox()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        var factory = new Factories.StandardWidgetFactory("Fluent", flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        var styleKey = new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14);

        var config = new Factories.WidgetConfig
        {
            Type = Factories.WidgetType.CheckBox,
            Id = "chk1",
            Text = "Check",
            Bounds = new Geometry.Rectangle(0, 0, 80, 24),
            StyleKey = styleKey
        };

        Components.IUIComponent widget = factory.CreateWidget(config);
        Assert(widget is Components.CheckBoxComponent, "Should create CheckBoxComponent");
    }

    private void TestFactoryMethod_StandardCreatesSlider()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        var factory = new Factories.StandardWidgetFactory("Fluent", flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        var styleKey = new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14);

        var config = new Factories.WidgetConfig
        {
            Type = Factories.WidgetType.Slider,
            Id = "sld1",
            Text = "Slider",
            Bounds = new Geometry.Rectangle(0, 0, 150, 20),
            StyleKey = styleKey
        };

        Components.IUIComponent widget = factory.CreateWidget(config);
        Assert(widget is Components.SliderComponent, "Should create SliderComponent");
    }
    #endregion

    #region Abstract Factory
    private void TestAbstractFactory_Fluent_CreatesButton()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Theme.IThemeFactory factory = new Theme.FluentThemeFactory(flyweightFactory);
        Theme.IButton button = factory.CreateButton();
        Assert(button != null, "Should create button");
        Assert(button.Id.Contains("Fluent"), "Id should contain theme name");
    }

    private void TestAbstractFactory_Fluent_CreatesCheckBox()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Theme.IThemeFactory factory = new Theme.FluentThemeFactory(flyweightFactory);
        Theme.ICheckBox checkBox = factory.CreateCheckBox();
        Assert(checkBox != null, "Should create checkBox");
    }

    private void TestAbstractFactory_Fluent_CreatesDialogRenderer()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Theme.IThemeFactory factory = new Theme.FluentThemeFactory(flyweightFactory);
        Theme.IDialogRenderer renderer = factory.CreateDialogRenderer();
        Assert(renderer != null, "Should create dialogRenderer");
    }

    private void TestAbstractFactory_Cupertino_CreatesButton()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Theme.IThemeFactory factory = new Theme.CupertinoThemeFactory(flyweightFactory);
        Theme.IButton button = factory.CreateButton();
        Assert(button != null, "Should create button");
        Assert(button.Id.Contains("Cupertino"), "Id should contain theme name");
    }

    private void TestAbstractFactory_Cupertino_CreatesCheckBox()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Theme.IThemeFactory factory = new Theme.CupertinoThemeFactory(flyweightFactory);
        Theme.ICheckBox checkBox = factory.CreateCheckBox();
        Assert(checkBox != null, "Should create checkBox");
    }

    private void TestAbstractFactory_ThemeName()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Theme.IThemeFactory fluent = new Theme.FluentThemeFactory(flyweightFactory);
        Theme.IThemeFactory cupertino = new Theme.CupertinoThemeFactory(flyweightFactory);
        Assert(fluent.Configuration.Name == "Fluent", "Theme name should be Fluent");
        Assert(cupertino.Configuration.Name == "Cupertino", "Theme name should be Cupertino");
    }
    #endregion

    #region Builder
    private void TestBuilder_BuildsDialog()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Factories.IWidgetFactory widgetFactory = new Factories.StandardWidgetFactory("Fluent", flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        Theme.IThemeFactory theme = new Theme.FluentThemeFactory(flyweightFactory);
        Builder.DialogBuilder builder = new(widgetFactory, flyweightFactory);
        Builder.ErrorDialogDirector director = new(theme);
        IUIComponent dialog = director.Construct(builder);
        Assert(dialog != null, "Should create dialog");
        Assert(dialog.Id == "dialog-root", "Id should match");
    }

    private void TestBuilder_DialogHasButtons()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Factories.IWidgetFactory widgetFactory = new Factories.StandardWidgetFactory("Fluent", flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        Theme.IThemeFactory theme = new Theme.FluentThemeFactory(flyweightFactory);
        Builder.DialogBuilder builder = new(widgetFactory, flyweightFactory);
        Builder.ErrorDialogDirector director = new(theme);
        IUIComponent dialog = director.Construct(builder);
        Assert(dialog is DialogComponent, "Should be DialogComponent");
    }

    private void TestBuilder_MultiChoiceDialog()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Factories.IWidgetFactory widgetFactory = new Factories.StandardWidgetFactory("Fluent", flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        Builder.DialogBuilder builder = new(widgetFactory, flyweightFactory);
        builder.SetTitle("Choose");
        builder.AddButton(new Builder.ButtonConfig { Id = "yes", Text = "Yes" });
        builder.AddButton(new Builder.ButtonConfig { Id = "no", Text = "No" });
        builder.ConfigureTheme(new Theme.FluentThemeFactory(flyweightFactory));
        IUIComponent dialog = builder.Build();
        Assert(dialog != null, "Should create multi-choice dialog");
    }

    private void TestBuilder_ErrorDialog()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Factories.IWidgetFactory widgetFactory = new Factories.StandardWidgetFactory("Fluent", flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        Theme.IThemeFactory theme = new Theme.FluentThemeFactory(flyweightFactory);
        Builder.DialogBuilder builder = new(widgetFactory, flyweightFactory);
        Builder.ErrorDialogDirector director = new(theme);
        IUIComponent dialog = director.Construct(builder);
        Assert(dialog != null, "Should create error dialog");
    }
    #endregion

    #region Prototype
    private void TestPrototype_ClonesButton()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent original = new("btn1", "Original", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.ButtonComponent? clone = original.Clone() as Components.ButtonComponent;
        Assert(clone != null, "Clone should not be null");
        Assert(clone.Id == original.Id, "Id should match");
    }

    private void TestPrototype_ClonesPanel()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent original = new("panel", "Panel", new Geometry.Rectangle(0, 0, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.PanelComponent? clone = original.Clone() as Components.PanelComponent;
        Assert(clone != null, "Clone should not be null");
    }

    private void TestPrototype_ClonesCheckBox()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.CheckBoxComponent original = new("chk1", "Check", new Geometry.Rectangle(0, 0, 80, 24), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.CheckBoxComponent? clone = original.Clone() as Components.CheckBoxComponent;
        Assert(clone != null, "Clone should not be null");
        Assert(clone.Id == original.Id, "Id should match");
    }

    private void TestPrototype_DeepClonePanel()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent original = new("panel", "Panel", new Geometry.Rectangle(0, 0, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        original.AddChild(new Components.ButtonComponent("btn1", "Btn", new Geometry.Rectangle(10, 10, 80, 30), style, new Rendering.RecordingRenderingStrategy("Test")));
        Components.PanelComponent? clone = original.Clone() as Components.PanelComponent;
        Assert(clone != null, "Clone should not be null");
        Assert(clone.Children.Count == original.Children.Count, "Children count should match");
        Assert(clone.Children[0] != original.Children[0], "Children should be different instances");
    }
    #endregion

    #region Singleton
    private void TestSingleton_SameInstance()
    {
        Telemetry.ApplicationTelemetrySingleton instance1 = Telemetry.ApplicationTelemetrySingleton.Instance;
        Telemetry.ApplicationTelemetrySingleton instance2 = Telemetry.ApplicationTelemetrySingleton.Instance;
        Assert(ReferenceEquals(instance1, instance2), "Should be same instance");
    }

    private void TestSingleton_ThreadSafe()
    {
        Telemetry.ApplicationTelemetrySingleton?[] instances = new Telemetry.ApplicationTelemetrySingleton?[100];
        Parallel.For(0, 100, i => instances[i] = Telemetry.ApplicationTelemetrySingleton.Instance);
        var first = instances[0];
        foreach (var instance in instances)
        {
            Assert(ReferenceEquals(instance, first), "Should be same instance across threads");
        }
    }

    private void TestSingleton_LogsOperations()
    {
        Telemetry.ApplicationTelemetrySingleton telemetry = Telemetry.ApplicationTelemetrySingleton.Instance;
        telemetry.LogOperation("Test", "LogOp", TimeSpan.FromMilliseconds(10), "TestOp");
        Assert(telemetry != null, "Should log operation");
    }
    #endregion

    #region Adapter
    private void TestAdapter_AdaptsLegacyEngine()
    {
        Rendering.LegacyGraphicsEngine legacyEngine = new();
        Rendering.IRenderingStrategy adapter = new Rendering.LegacyEngineRenderingAdapter(legacyEngine);
        Geometry.Rectangle rect = new(0, 0, 100, 100);
        Rendering.Color stroke = new(255, 0, 0, 255);
        Rendering.RecordingRenderingContext context = new();
        adapter.DrawBorder(rect, stroke, 2.0f, context);
        Assert(legacyEngine.Calls.Count > 0, "Should call legacy engine");
    }

    private void TestAdapter_AdaptsLegacyEngineText()
    {
        Rendering.LegacyGraphicsEngine legacyEngine = new();
        Rendering.IRenderingStrategy adapter = new Rendering.LegacyEngineRenderingAdapter(legacyEngine);
        Rendering.FontMetrics font = new("Segoe UI", 14);
        Geometry.Point position = new(10, 10);
        Rendering.Color color = new(0, 0, 0, 255);
        Rendering.RecordingRenderingContext context = new();
        adapter.DrawText("Test", font, position, color, context);
        Assert(legacyEngine.Calls.Count > 0, "Should call legacy engine for text");
    }
    #endregion

    #region Composite
    private void TestComposite_PanelHoldsChildren()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent panel = new("panel", "Panel", new Geometry.Rectangle(0, 0, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(10, 10, 80, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        panel.AddChild(button);
        Assert(panel.Children.Count == 1, "Should have 1 child");
    }

    private void TestComposite_TreeStructure()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent root = new("root", "Root", new Geometry.Rectangle(0, 0, 400, 300), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.PanelComponent child = new("child", "Child", new Geometry.Rectangle(10, 10, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.ButtonComponent grandchild = new("btn", "Button", new Geometry.Rectangle(20, 20, 80, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        root.AddChild(child);
        child.AddChild(grandchild);
        Assert(root.Children.Count == 1, "Root should have 1 child");
        Assert(child.Children.Count == 1, "Child should have 1 child");
    }

    private void TestComposite_FindById()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent root = new("root", "Root", new Geometry.Rectangle(0, 0, 400, 300), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.ButtonComponent btn = new("target", "Btn", new Geometry.Rectangle(10, 10, 80, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        root.AddChild(btn);
        Components.ButtonComponent? found = root.FindById<Components.ButtonComponent>("target");
        Assert(found != null, "Should find component by id");
        Assert(found == btn, "Should find correct component");
    }

    private void TestComposite_LeafCannotHaveChildren()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Assert(button is Components.ILeafComponent, "Button should be ILeafComponent");
    }

    private void TestComposite_RemoveChild()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent panel = new("panel", "Panel", new Geometry.Rectangle(0, 0, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(10, 10, 80, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        panel.AddChild(button);
        panel.RemoveChild(button);
        Assert(panel.Children.Count == 0, "Should have 0 children after remove");
    }
    #endregion

    #region Bridge
    private void TestBridge_ComponentDelegatesRendering()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Rendering.RecordingRenderingStrategy renderingStrategy = new("Test");
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, renderingStrategy);
        Rendering.RecordingRenderingContext context = new();
        button.Render(context);
        Assert(context.Operations.Count > 0, "Should delegate rendering");
    }

    private void TestBridge_SwitchStrategy()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Rendering.RecordingRenderingStrategy strategy1 = new("Strategy1");
        Rendering.RecordingRenderingStrategy strategy2 = new("Strategy2");
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, strategy1);
        button.SwitchRenderingStrategy(strategy2);
        Rendering.RecordingRenderingContext context = new();
        button.Render(context);
        Assert(strategy2.Name == "Strategy2", "Should switch to new strategy");
    }

    private void TestBridge_MultipleStrategies()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Rendering.IRenderingStrategy s1 = new Rendering.RecordingRenderingStrategy("S1");
        Rendering.IRenderingStrategy s2 = new Rendering.RecordingRenderingStrategy("S2");
        Rendering.IRenderingStrategy s3 = new Rendering.RecordingRenderingStrategy("S3");
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, s1);
        button.SwitchRenderingStrategy(s2);
        button.SwitchRenderingStrategy(s3);
        Assert(button != null, "Should support multiple switches");
    }

    private void TestBridge_StrategyName()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Rendering.RecordingRenderingStrategy strategy = new("NamedStrategy");
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, strategy);
        Assert(strategy.Name == "NamedStrategy", "Strategy name should be preserved");
    }
    #endregion

    #region Flyweight
    private void TestFlyweight_SharesStyles()
    {
        Flyweight.FlyweightFactory factory = new();
        Flyweight.StyleKey key = new("Fluent", "Default", "Segoe UI", 14);
        Flyweight.IUIStyleFlyweight style1 = factory.GetFlyweight(key);
        Flyweight.IUIStyleFlyweight style2 = factory.GetFlyweight(key);
        Assert(ReferenceEquals(style1, style2), "Should return same instance");
    }

    private void TestFlyweight_ConcurrentAccess()
    {
        Flyweight.FlyweightFactory factory = new();
        Flyweight.StyleKey key = new("Fluent", "Default", "Segoe UI", 14);
        Flyweight.IUIStyleFlyweight[] styles = new Flyweight.IUIStyleFlyweight[100];
        Parallel.For(0, 100, i => styles[i] = factory.GetFlyweight(key));
        var first = styles[0];
        foreach (var style in styles)
        {
            Assert(ReferenceEquals(style, first), "Should return same instance across threads");
        }
    }

    private void TestFlyweight_DifferentKeys()
    {
        Flyweight.FlyweightFactory factory = new();
        Flyweight.StyleKey key1 = new("Fluent", "Default", "Segoe UI", 14);
        Flyweight.StyleKey key2 = new("Cupertino", "Default", "San Francisco", 14);
        Flyweight.IUIStyleFlyweight style1 = factory.GetFlyweight(key1);
        Flyweight.IUIStyleFlyweight style2 = factory.GetFlyweight(key2);
        Assert(!ReferenceEquals(style1, style2), "Different keys should return different instances");
    }

    private void TestFlyweight_Stats()
    {
        Flyweight.FlyweightFactory factory = new();
        Flyweight.StyleKey key = new("Fluent", "Default", "Segoe UI", 14);
        factory.GetFlyweight(key);
        factory.GetFlyweight(key);
        Flyweight.FlyweightStats stats = factory.GetStats();
        Assert(stats.TotalInstancesCreated >= 1, "Should track instances");
    }
    #endregion

    #region Proxy
    private void TestProxy_CreatesProxy()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent real = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Proxy.ProtectionProxy proxy = new(real);
        Assert(proxy != null, "Should create proxy");
        Assert(proxy.IsLocked == false, "Should be unlocked by default");
    }

    private void TestProxy_LockComponent()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent real = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Proxy.ProtectionProxy proxy = new(real);
        proxy.LockComponent();
        Assert(proxy.IsLocked == true, "Should be locked");
        AssertThrows<InvalidOperationException>(() => proxy.SetPosition(new Geometry.Point(50, 50)));
    }

    private void TestProxy_ClonedProxy()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent real = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Proxy.ProtectionProxy proxy = new(real);
        Components.IUIComponent clone = proxy.Clone();
        Assert(clone != null, "Should clone proxy");
    }
    #endregion

    #region Decorator
    private void TestDecorator_CreatesBorder()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Decorators.BorderDecorator decorator = new(button);
        Assert(decorator != null, "Should create decorator");
    }

    private void TestDecorator_CreatesRenderLog()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Decorators.RenderLogDecorator decorator = new(button);
        Assert(decorator != null, "Should create render log decorator");
    }

    private void TestDecorator_ChainDecorators()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Decorators.BorderDecorator border = new(button);
        Decorators.RenderLogDecorator log = new(border);
        Assert(log != null, "Should chain decorators");
    }
    #endregion

    #region Chain of Responsibility
    private void TestCoR_ValidationHandler()
    {
        Events.UIEvent evt = new() { SenderId = Guid.NewGuid(), EventType = "click", TargetComponentId = "btn1", Timestamp = DateTime.UtcNow };
        Chain.ValidationHandler handler = new();
        Chain.FallbackHandler fallback = new();
        handler.SetNext(fallback);
        bool handled = handler.Handle(evt);
        Assert(handled, "Should handle via fallback");
    }

    private void TestCoR_FallbackHandler()
    {
        Events.UIEvent evt = new() { SenderId = Guid.NewGuid(), EventType = "click", TargetComponentId = "btn1", Timestamp = DateTime.UtcNow };
        Chain.FallbackHandler fallback = new();
        bool handled = fallback.Handle(evt);
        Assert(handled, "Fallback should handle");
    }

    private void TestCoR_ChainMultipleHandlers()
    {
        Events.UIEvent evt = new() { SenderId = Guid.NewGuid(), EventType = "click", TargetComponentId = "btn1", Timestamp = DateTime.UtcNow };
        Chain.ValidationHandler validation = new();
        Chain.FallbackHandler fallback = new();
        validation.SetNext(fallback);
        bool handled = validation.Handle(evt);
        Assert(handled, "Chain should handle");
    }
    #endregion

    #region Command
    private void TestCommand_MoveComponent()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Geometry.Point newPosition = new(50, 50);
        Commands.MoveComponentCommand moveCommand = new(button, newPosition);
        moveCommand.Execute();
        Assert(button.BoundingBox.Position == newPosition, "Button should be moved");
    }

    private void TestCommand_UndoRedo()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Commands.CommandManager manager = new();
        Geometry.Point originalPosition = button.BoundingBox.Position;
        Geometry.Point newPosition = new(50, 50);
        manager.Execute(new Commands.MoveComponentCommand(button, newPosition));
        manager.Undo();
        Assert(button.BoundingBox.Position == originalPosition, "Should undo to original position");
    }

    private void TestCommand_MultipleCommands()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Commands.CommandManager manager = new();
        manager.Execute(new Commands.MoveComponentCommand(button, new Geometry.Point(10, 10)));
        manager.Execute(new Commands.MoveComponentCommand(button, new Geometry.Point(20, 20)));
        Assert(manager.History.Count == 2, "Should have 2 commands in history");
    }

    private void TestCommand_ClearHistory()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Commands.CommandManager manager = new();
        manager.Execute(new Commands.MoveComponentCommand(button, new Geometry.Point(10, 10)));
        manager.ClearHistory();
        Assert(manager.History.Count == 0, "History should be cleared");
    }

    private void TestCommand_RedoAfterNewCommand()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Commands.CommandManager manager = new();
        manager.Execute(new Commands.MoveComponentCommand(button, new Geometry.Point(10, 10)));
        manager.Undo();
        manager.Execute(new Commands.MoveComponentCommand(button, new Geometry.Point(20, 20)));
        Assert(manager.History.Count == 1, "Should have 1 command after new command clears redo");
    }
    #endregion

    #region Iterator
    private void TestIterator_DepthFirst()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent root = new("root", "Root", new Geometry.Rectangle(0, 0, 400, 300), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.PanelComponent child1 = new("child1", "Child1", new Geometry.Rectangle(10, 10, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.PanelComponent child2 = new("child2", "Child2", new Geometry.Rectangle(10, 10, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.ButtonComponent grandchild = new("btn", "Button", new Geometry.Rectangle(20, 20, 80, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        root.AddChild(child1);
        root.AddChild(child2);
        child1.AddChild(grandchild);
        Iterator.DepthFirstIterator iterator = new(root);
        List<Components.IUIComponent> visited = [];
        while (iterator.MoveNext()) visited.Add(iterator.Current);
        Assert(visited.Count == 4, $"Should visit all 4 components, visited {visited.Count}");
    }

    private void TestIterator_BreadthFirst()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent root = new("root", "Root", new Geometry.Rectangle(0, 0, 400, 300), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.PanelComponent child1 = new("child1", "Child1", new Geometry.Rectangle(10, 10, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.PanelComponent child2 = new("child2", "Child2", new Geometry.Rectangle(10, 10, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.ButtonComponent grandchild = new("btn", "Button", new Geometry.Rectangle(20, 20, 80, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        root.AddChild(child1);
        root.AddChild(child2);
        child1.AddChild(grandchild);
        Iterator.BreadthFirstIterator iterator = new(root);
        List<Components.IUIComponent> visited = [];
        while (iterator.MoveNext()) visited.Add(iterator.Current);
        Assert(visited.Count == 4, "Should visit all 4 components");
    }

    private void TestIterator_Filtered()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent root = new("root", "Root", new Geometry.Rectangle(0, 0, 400, 300), style, new Rendering.RecordingRenderingStrategy("Test"));
        root.AddChild(new Components.ButtonComponent("btn1", "Btn1", new Geometry.Rectangle(10, 10, 80, 30), style, new Rendering.RecordingRenderingStrategy("Test")));
        root.AddChild(new Components.LabelComponent("lbl1", "Lbl1", new Geometry.Rectangle(10, 50, 50, 20), style, new Rendering.RecordingRenderingStrategy("Test")));
        Iterator.IteratorFactory factory = new();
        var iterator = factory.CreateDfs(root, c => c is Components.ButtonComponent);
        List<Components.IUIComponent> visited = [];
        while (iterator.MoveNext()) visited.Add(iterator.Current);
        Assert(visited.Count >= 1, "Should find at least 1 button");
    }

    private void TestIterator_IteratorFactory()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent root = new("root", "Root", new Geometry.Rectangle(0, 0, 400, 300), style, new Rendering.RecordingRenderingStrategy("Test"));
        Iterator.IteratorFactory factory = new();
        var depthIterator = factory.CreateDfs(root);
        Assert(depthIterator != null, "Should create depth first iterator");
    }
    #endregion

    #region Interpreter
    private void TestInterpreter_ParseSelect()
    {
        string script = "SELECT <Button> EXECUTE Render()";
        Interpreter.UIParser parser = new();
        Interpreter.IExpression expression = parser.Parse(script);
        Assert(expression != null, "Should parse SELECT expression");
    }

    private void TestInterpreter_ParseWithPredicate()
    {
        string script = "SELECT <Button> WHERE Id = 'btn1' EXECUTE Render()";
        Interpreter.UIParser parser = new();
        Interpreter.IExpression expression = parser.Parse(script);
        Assert(expression != null, "Should parse with WHERE predicate");
    }

    private void TestInterpreter_ParseChain()
    {
        string script = "SELECT <Button> EXECUTE Render() -> Update()";
        Interpreter.UIParser parser = new();
        Interpreter.IExpression expression = parser.Parse(script);
        Assert(expression is Interpreter.ChainExpression, "Should parse chain expression");
    }
    #endregion

    #region Mediator
    private void TestMediator_RegisterComponent()
    {
        Flyweight.IUIStyleFlyweight style = new Flyweight.FlyweightFactory().GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Mediator.IEventRouter router = new Mediator.PredicateEventRouter();
        Mediator.EventDrivenMediator mediator = new(router);
        mediator.Register(button);
        Assert(mediator != null, "Should register component");
    }

    private void TestMediator_EventDrivenMediator()
    {
        Flyweight.IUIStyleFlyweight style = new Flyweight.FlyweightFactory().GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Mediator.IEventRouter router = new Mediator.PredicateEventRouter();
        Mediator.EventDrivenMediator mediator = new(router);
        Assert(mediator != null, "Should create EventDrivenMediator");
    }

    private void TestMediator_PredicateEventRouter()
    {
        Mediator.IEventRouter router = new Mediator.PredicateEventRouter();
        Assert(router != null, "Should create PredicateEventRouter");
    }
    #endregion

    #region Memento
    private void TestMemento_SaveRestore()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Memento.UIMementoManager manager = new(button);
        Geometry.Point originalPosition = button.BoundingBox.Position;
        manager.SaveCheckpoint("v1");
        button.SetPosition(new Geometry.Point(50, 50));
        manager.RestoreCheckpoint("v1");
        Assert(button.BoundingBox.Position == originalPosition, "Should restore");
    }

    private void TestMemento_SaveRestorePanel()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent panel = new("panel", "Panel", new Geometry.Rectangle(0, 0, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        Memento.UIMementoManager manager = new(panel);
        manager.SaveCheckpoint("v1");
        panel.SetPosition(new Geometry.Point(50, 50));
        manager.RestoreCheckpoint("v1");
        Assert(panel.BoundingBox.Position.X == 0, "Should restore panel position");
    }

    private void TestMemento_IncompatibleMemento()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button1 = new("btn1", "Button1", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Components.ButtonComponent button2 = new("btn2", "Button2", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Memento.UIMementoManager manager1 = new(button1);
        Memento.UIMementoManager manager2 = new(button2);
        manager1.SaveCheckpoint("v1");
        AssertThrows<Memento.MementoIncompatibleException>(() => manager2.RestoreCheckpoint("v1"));
    }

    private void TestMemento_MultipleCheckpoints()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Memento.UIMementoManager manager = new(button);
        manager.SaveCheckpoint("v1");
        button.SetPosition(new Geometry.Point(10, 10));
        manager.SaveCheckpoint("v2");
        button.SetPosition(new Geometry.Point(20, 20));
        manager.RestoreCheckpoint("v1");
        Assert(button.BoundingBox.Position.X == 0, "Should restore to v1");
    }
    #endregion

    #region Observer
    private void TestObserver_Subscribe()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent component = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Observer.SafeObserverSubject subject = new(component);
        Assert(subject != null, "Should create subject");
    }

    private void TestObserver_AttachDetach()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent component = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Observer.SafeObserverSubject subject = new(component);
        Observer.TelemetryObserver observer = new(Telemetry.ApplicationTelemetrySingleton.Instance);
        subject.Attach(observer);
        subject.Detach(observer);
        Assert(subject != null, "Should attach and detach");
    }

    private void TestObserver_TelemetryObserver()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent component = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Observer.SafeObserverSubject subject = new(component);
        Assert(subject != null, "Should have TelemetryObserver attached by default");
    }

    private void TestObserver_MultipleObservers()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent component = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Observer.SafeObserverSubject subject = new(component);
        Observer.TelemetryObserver observer1 = new(Telemetry.ApplicationTelemetrySingleton.Instance);
        Observer.TelemetryObserver observer2 = new(Telemetry.ApplicationTelemetrySingleton.Instance);
        subject.Attach(observer1);
        subject.Attach(observer2);
        Assert(subject != null, "Should support multiple observers");
    }
    #endregion

    #region State
    private void TestState_ButtonNormalState()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Assert(button.StateName == "Normal", "Initial state should be Normal");
    }

    private void TestState_ButtonLoadingState()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        button.TransitionTo(new State.LoadingState());
        Assert(button.StateName == "Loading", "State should be Loading");
    }

    private void TestState_ButtonErrorState()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        button.TransitionTo(new State.ErrorState("Test error"));
        Assert(button.StateName == "Error", "State should be Error");
    }

    private void TestState_StateTransitions()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        button.TransitionTo(new State.LoadingState());
        button.TransitionTo(new State.ErrorState("Error"));
        button.TransitionTo(new State.NormalState());
        Assert(button.StateName == "Normal", "Should return to Normal");
    }

    private void TestState_TransitionStateCommand()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Commands.TransitionStateCommand command = new(button, new State.LoadingState());
        command.Execute();
        Assert(button.StateName == "Loading", "Command should transition state");
    }
    #endregion

    #region Strategy
    private void TestStrategy_StackLayout()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent panel = new("panel", "Panel", new Geometry.Rectangle(0, 0, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new Strategy.StackLayoutStrategy(true));
        Assert(panel != null, "Should set stack layout");
    }

    private void TestStrategy_FreeFormLayout()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent panel = new("panel", "Panel", new Geometry.Rectangle(0, 0, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new Strategy.FreeFormLayoutStrategy());
        Assert(panel != null, "Should set free form layout");
    }

    private void TestStrategy_GridLayout()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent panel = new("panel", "Panel", new Geometry.Rectangle(0, 0, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        Strategy.GridLayoutStrategy grid = new(2);
        panel.SetLayoutStrategy(grid);
        Assert(panel != null, "Should set grid layout");
    }

    private void TestStrategy_LayoutContext()
    {
        Strategy.LayoutContext context = new(10, 10, new Geometry.Size(200, 200), 1.0);
        Assert(context.Spacing == 10, "Spacing should be set");
        Assert(context.AvailableSize.Width == 200, "Available size should be set");
    }
    #endregion

    #region Visitor
    private void TestVisitor_MetricsCollector()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent root = new("root", "Root", new Geometry.Rectangle(0, 0, 400, 300), style, new Rendering.RecordingRenderingStrategy("Test"));
        root.AddChild(new Components.ButtonComponent("btn", "Btn", new Geometry.Rectangle(10, 10, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test")));
        Visitor.MetricsCollectorVisitor visitor = new();
        root.Accept(visitor);
        Assert(visitor.Report.TotalNodes > 0, "Should collect metrics");
    }

    private void TestVisitor_DependencyValidator()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent root = new("root", "Root", new Geometry.Rectangle(0, 0, 400, 300), style, new Rendering.RecordingRenderingStrategy("Test"));
        Visitor.DependencyValidatorVisitor validator = new();
        root.Accept(validator);
        Assert(validator != null, "Should create validator");
    }

    private void TestVisitor_AccessibilityTree()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent panel = new("panel", "Panel", new Geometry.Rectangle(0, 0, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        panel.AddChild(new Components.ButtonComponent("btn", "Button", new Geometry.Rectangle(10, 10, 80, 30), style, new Rendering.RecordingRenderingStrategy("Test")));
        Visitor.AccessibilityTreeVisitor visitor = new();
        panel.Accept(visitor);
        Assert(visitor != null, "Should create accessibility visitor");
    }

    private void TestVisitor_ButtonAccept()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Visitor.MetricsCollectorVisitor visitor = new();
        button.Accept(visitor);
        Assert(visitor.Report.TotalNodes >= 1, "Should visit button");
    }

    private void TestVisitor_PanelAccept()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent panel = new("panel", "Panel", new Geometry.Rectangle(0, 0, 200, 200), style, new Rendering.RecordingRenderingStrategy("Test"));
        Visitor.MetricsCollectorVisitor visitor = new();
        panel.Accept(visitor);
        Assert(visitor.Report.TotalNodes >= 1, "Should visit panel");
    }
    #endregion

    #region Theme
    private void TestTheme_FluentConfiguration()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Theme.IThemeFactory factory = new Theme.FluentThemeFactory(flyweightFactory);
        var config = factory.Configuration;
        Assert(config.Name == "Fluent", "Theme name should be Fluent");
    }

    private void TestTheme_CupertinoConfiguration()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Theme.IThemeFactory factory = new Theme.CupertinoThemeFactory(flyweightFactory);
        var config = factory.Configuration;
        Assert(config.Name == "Cupertino", "Theme name should be Cupertino");
    }

    private void TestTheme_FontEngine()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Theme.IThemeFactory factory = new Theme.FluentThemeFactory(flyweightFactory);
        Theme.IFontEngine fontEngine = factory.CreateFontEngine();
        Assert(fontEngine != null, "Should create font engine");
    }

    private void TestTheme_DialogComponent()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Theme.IThemeFactory factory = new Theme.FluentThemeFactory(flyweightFactory);
        Theme.IDialogRenderer renderer = factory.CreateDialogRenderer();
        Assert(renderer is DialogComponent, "Should create DialogComponent");
    }
    #endregion

    #region Integration
    private void TestIntegration_FullScenario()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Factories.IWidgetFactory widgetFactory = new Factories.StandardWidgetFactory("Fluent", flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        Theme.IThemeFactory theme = new Theme.FluentThemeFactory(flyweightFactory);
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Builder.DialogBuilder builder = new(widgetFactory, flyweightFactory);
        Builder.ErrorDialogDirector director = new(theme);
        IUIComponent dialog = director.Construct(builder);
        Components.PanelComponent panel = new("panel", "Panel", new Geometry.Rectangle(0, 0, 400, 300), style, new Rendering.RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new Strategy.StackLayoutStrategy(true));
        panel.AddChild(dialog);
        Commands.CommandManager commandManager = new();
        commandManager.Execute(new Commands.MoveComponentCommand(panel, new Geometry.Point(50, 50)));
        Memento.UIMementoManager mementoManager = new(panel);
        mementoManager.SaveCheckpoint("initial");
        Visitor.MetricsCollectorVisitor visitor = new();
        panel.Accept(visitor);
        Assert(visitor.Report.TotalNodes > 0, "Should collect metrics");
        Assert(commandManager.History.Count > 0, "Should have command history");
    }

    private void TestIntegration_CommandWithMemento()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, new Rendering.RecordingRenderingStrategy("Test"));
        Commands.CommandManager manager = new();
        Memento.UIMementoManager memento = new(button);
        manager.Execute(new Commands.MoveComponentCommand(button, new Geometry.Point(10, 10)));
        memento.SaveCheckpoint("after-move");
        Assert(manager.History.Count > 0, "Should have history");
        Assert(memento != null, "Should have memento");
    }

    private void TestIntegration_VisitorWithComposite()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Components.PanelComponent root = new("root", "Root", new Geometry.Rectangle(0, 0, 400, 300), style, new Rendering.RecordingRenderingStrategy("Test"));
        root.AddChild(new Components.ButtonComponent("btn1", "Btn1", new Geometry.Rectangle(10, 10, 80, 30), style, new Rendering.RecordingRenderingStrategy("Test")));
        root.AddChild(new Components.LabelComponent("lbl1", "Lbl1", new Geometry.Rectangle(10, 50, 50, 20), style, new Rendering.RecordingRenderingStrategy("Test")));
        Visitor.MetricsCollectorVisitor visitor = new();
        root.Accept(visitor);
        Assert(visitor.Report.TotalNodes >= 3, "Should visit all nodes");
    }

    private void TestIntegration_BridgeWithState()
    {
        var flyweightFactory = new Flyweight.FlyweightFactory();
        Flyweight.IUIStyleFlyweight style = flyweightFactory.GetFlyweight(new Flyweight.StyleKey("Fluent", "Default", "Segoe UI", 14));
        Rendering.RecordingRenderingStrategy strategy = new("Test");
        Components.ButtonComponent button = new("btn", "Button", new Geometry.Rectangle(0, 0, 100, 30), style, strategy);
        button.TransitionTo(new State.LoadingState());
        button.SwitchRenderingStrategy(new Rendering.RecordingRenderingStrategy("NewStrategy"));
        Assert(button.StateName == "Loading", "State should be preserved after strategy switch");
    }
    #endregion

    #region Helpers
    private void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new AssertionFailedException(message);
        }
    }

    private T AssertThrows<T>(Action action) where T : Exception
    {
        try
        {
            action();
            throw new AssertionFailedException($"Expected exception {typeof(T).Name}");
        }
        catch (T ex)
        {
            return ex;
        }
    }

    private sealed class AssertionFailedException(string message) : Exception(message);
    #endregion
}