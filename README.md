# CrossPlatformUISimulator

Проект реализации 23 паттернов проектирования на примере симулятора кроссплатформенного UI.

## Требования

- .NET 10.0 SDK
- C# 11+

## Структура проекта

```
CrossPlatformUISimulator/
├── Program.cs                          # Точка входа, запуск тестов и раннеров
├── CrossPlatformUISimulator.csproj     # Проектный файл
├── CrossPlatformUISimulator.slnx       # Решение
└── src/
    ├── builder/                        # Builder + Config классы
    │   ├── IContainerBuilder.cs
    │   ├── DialogBuilder.cs
    │   ├── ButtonConfig.cs
    │   ├── CheckBoxConfig.cs
    │   ├── TextBoxConfig.cs
    │   ├── SliderConfig.cs
    │   ├── IconSource.cs
    │   ├── DialogBuilder.cs
    │   ├── ErrorDialogDirector.cs
    │   └── MultiChoiceDialogDirector.cs
    │
    ├── factories/                      # Factory Method + Abstract Factory
    │   ├── IWidgetFactory.cs
    │   ├── StandardWidgetFactory.cs
    │   ├── DebugWidgetFactory.cs
    │   ├── RegistryWidgetFactory.cs
    │   ├── WidgetType.cs
    │   └── WidgetConfig.cs
    │
    ├── prototype/                      # Prototype
    │   └── IPrototypical.cs
    │
    ├── singleton/                      # Singleton
    │   └── (реализован в ApplicationTelemetrySingleton.cs)
    │
    ├── adapter/                        # Adapter
    │   └── (адаптеры для совместимости)
    │
    ├── bridge/                         # Bridge
    │   └── (разделение абстракции и реализации)
    │
    ├── composite/                      # Composite
    │   ├── IUIComponent.cs
    │   ├── UIComponentBase.cs
    │   ├── LeafComponentBase.cs
    │   ├── ContainerComponentBase.cs
    │   ├── IContainerComponent.cs
    │   ├── PanelComponent.cs
    │   ├── DialogComponent.cs
    │   └── (ButtonComponent, CheckBoxComponent, etc.)
    │
    ├── flyweight/                      # Flyweight
    │   ├── IUIStyleFlyweight.cs
    │   ├── UIStyleFlyweight.cs
    │   ├── StyleKey.cs
    │   ├── FlyweightFactory.cs
    │   └── FlyweightStats.cs
    │
    ├── proxy/                          # Proxy
    │   ├── ILazyComponentProxy.cs
    │   ├── ProxyComponent.cs
    │   └── ProtectionProxy.cs
    │
    ├── chain/                          # Chain of Responsibility
    │   ├── IUIEventHandler.cs
    │   ├── UIEventHandlerBase.cs
    │   ├── ValidationHandler.cs
    │   ├── RoutingHandler.cs
    │   ├── ThrottlingHandler.cs
    │   └── FallbackHandler.cs
    │
    ├── commands/                       # Command
    │   ├── IUICommand.cs
    │   ├── CommandManager.cs
    │   ├── MoveComponentCommand.cs
    │   ├── TransitionStateCommand.cs
    │   ├── ApplyThemeCommand.cs
    │   └── MacroCommand.cs
    │
    ├── interpreter/                    # Interpreter
    │   ├── IExpression.cs
    │   ├── SelectExpression.cs
    │   ├── ChainExpression.cs
    │   ├── ActionExpression.cs
    │   ├── PredicateExpression.cs
    │   ├── TypeSelectorExpression.cs
    │   ├── UIParser.cs
    │   ├── UIInterpreterContext.cs
    │   └── DslSimulationRunner.cs
    │
    ├── iterator/                       # Iterator
    │   ├── IUIComponentIterator.cs
    │   ├── IIteratorFactory.cs
    │   ├── DepthFirstIterator.cs
    │   ├── BreadthFirstIterator.cs
    │   ├── FilteredIterator.cs
    │   └── IteratorFactory.cs
    │
    ├── mediator/                       # Mediator
    │   ├── IUIComponentMediator.cs
    │   ├── IEventRouter.cs
    │   ├── EventDrivenMediator.cs
    │   ├── PredicateEventRouter.cs
    │   └── Subscription.cs
    │
    ├── memento/                        # Memento
    │   ├── IMemento.cs
    │   ├── IOriginator.cs
    │   ├── Checkpoint.cs
    │   ├── UIMementoManager.cs
    │   └── MementoIncompatibleException.cs
    │
    ├── observer/                       # Observer
    │   ├── IUIStateObserver.cs
    │   ├── IUIStateSubject.cs
    │   ├── UIStateChangeData.cs
    │   ├── SafeObserverSubject.cs
    │   ├── TelemetryObserver.cs
    │   └── ReactiveLifecycleRunner.cs
    │
    ├── state/                          # State
    │   ├── IComponentState.cs
    │   ├── NormalState.cs
    │   ├── LoadingState.cs
    │   ├── DisabledState.cs
    │   └── (другие состояния)
    │
    ├── strategy/                       # Strategy
    │   ├── ILayoutStrategy.cs
    │   ├── FreeFormLayoutStrategy.cs
    │   ├── StackLayoutStrategy.cs
    │   ├── GridLayoutStrategy.cs
    │   └── LayoutContext.cs
    │
    ├── template/                       # Template Method
    │   ├── UIComponentLifecycleBase.cs
    │   ├── StandardComponentLifecycle.cs
    │   ├── ComplexContainerLifecycle.cs
    │   └── StrategyTemplateRunner.cs
    │
    ├── visitor/                        # Visitor
    │   ├── IUIComponentVisitor.cs
    │   ├── MetricsCollectorVisitor.cs
    │   ├── DependencyValidatorVisitor.cs
    │   └── VisitorCapstoneRunner.cs
    │
    ├── decorators/                     # Decorator
    │   ├── DecoratorComponent.cs
    │   ├── BorderDecorator.cs
    │   └── RenderLogDecorator.cs
    │
    ├── components/                     # Компоненты UI
    │   ├── ButtonComponent.cs
    │   ├── CheckBoxComponent.cs
    │   ├── TextBoxComponent.cs
    │   ├── SliderComponent.cs
    │   ├── LabelComponent.cs
    │   ├── PanelComponent.cs
    │   └── DialogComponent.cs
    │
    ├── geometry/                       # Геометрия
    │   ├── Point.cs
    │   ├── Rectangle.cs
    │   └── Size.cs
    │
    ├── rendering/                      # Рендеринг
    │   ├── IRenderingStrategy.cs
    │   ├── IRenderingContext.cs
    │   ├── ConsoleRenderingStrategy.cs
    │   └── RecordingRenderingStrategy.cs
    │
    ├── telemetry/                      # Телеметрия
    │   └── ApplicationTelemetrySingleton.cs
    │
    ├── theme/                          # Темы
    │   └── ThemeManager.cs
    │
    ├── host/                           # Хостинг приложения
    │   └── ApplicationHost.cs
    │
    ├── tests/                          # Unit-тесты
    │   ├── FlyweightProxyTests.cs
    │   ├── ChainCommandTests.cs
    │   ├── IteratorInterpreterTests.cs
    │   ├── MediatorMementoTests.cs
    │   ├── ObserverStateTests.cs
    │   ├── StrategyTemplateTests.cs
    │   ├── TemplateMethodTests.cs
    │   └── VisitorCapstoneTests.cs
    │
    ├── capstone/                       # Финальная интеграция
    │   └── FullLifecycleCapstoneRunner.cs
    │
    └── lifecycle/                      # Жизненный цикл
        ├── UIComponentLifecycleBase.cs
        ├── StandardComponentLifecycle.cs
        └── ComplexContainerLifecycle.cs
```

## Соответствие модулей заданиям

| Задача | Паттерны | Модули | Тесты |
|--------|----------|--------|-------|
| **Задача 1** | Factory Method + Abstract Factory | `src/factories/` | — |
| **Задача 2** | Builder + Prototype | `src/builder/`, `src/prototype/` | — |
| **Задача 3** | Singleton + Adapter | `src/telemetry/`, `src/adapter/` | — |
| **Задача 4** | Bridge + Composite | `src/components/`, `src/rendering/` | — |
| **Задача 6** | Flyweight + Proxy | `src/flyweight/`, `src/proxy/` | `FlyweightProxyTests.cs` |
| **Задача 7** | Chain of Responsibility + Command | `src/chain/`, `src/commands/` | `ChainCommandTests.cs` |
| **Задача 8** | Iterator + Interpreter | `src/iterator/`, `src/interpreter/` | `IteratorInterpreterTests.cs` |
| **Задача 9** | Mediator + Memento | `src/mediator/`, `src/memento/` | `MediatorMementoTests.cs` |
| **Задача 10** | Observer + State | `src/observer/`, `src/state/` | `ObserverStateTests.cs` |
| **Задача 11** | Strategy + Template Method | `src/strategy/`, `src/lifecycle/` | `StrategyTemplateTests.cs`, `TemplateMethodTests.cs` |
| **Задача 12** | Visitor + Capstone | `src/visitor/`, `src/capstone/` | `VisitorCapstoneTests.cs` |

## Реализованные паттерны (23)

### Порождающие (5)
1. **Factory Method** — `IWidgetFactory`, `StandardWidgetFactory`, `DebugWidgetFactory`
2. **Abstract Factory** — `RegistryWidgetFactory` с регистрацией фабрик
3. **Builder** — `DialogBuilder`, `IContainerBuilder`, директоры
4. **Prototype** — `IPrototypical`, клонирование компонентов
5. **Singleton** — `ApplicationTelemetrySingleton`, `FlyweightStats`

### Структурные (7)
6. **Adapter** — адаптеры для совместимости интерфейсов
7. **Bridge** — разделение `IUIComponent` и `IRenderingStrategy`
8. **Composite** — `IUIComponent`, `ContainerComponentBase`, `LeafComponentBase`
9. **Decorator** — `DecoratorComponent`, `BorderDecorator`, `RenderLogDecorator`
10. **Flyweight** — `UIStyleFlyweight`, `FlyweightFactory`, `StyleKey`
11. **Proxy** — `ProxyComponent` (ленивая загрузка), `ProtectionProxy` (контроль доступа)

### Поведенческие (11)
12. **Chain of Responsibility** — `UIEventHandlerBase`, `ValidationHandler`, `RoutingHandler`, `ThrottlingHandler`, `FallbackHandler`
13. **Command** — `IUICommand`, `CommandManager`, `MoveComponentCommand`, `MacroCommand`
14. **Interpreter** — `IExpression`, `UIParser`, DSL для UI
15. **Iterator** — `IUIComponentIterator`, `DepthFirstIterator`, `BreadthFirstIterator`, `FilteredIterator`
16. **Mediator** — `EventDrivenMediator`, `IEventRouter`, `PredicateEventRouter`
17. **Memento** — `UIMementoManager`, `Checkpoint`, `IMemento`
18. **Observer** — `IUIStateObserver`, `SafeObserverSubject`, `TelemetryObserver`
19. **State** — `IComponentState`, `NormalState`, `LoadingState`, `DisabledState`
20. **Strategy** — `ILayoutStrategy`, `FreeFormLayoutStrategy`, `StackLayoutStrategy`
21. **Template Method** — `UIComponentLifecycleBase`, скелет алгоритма
22. **Visitor** — `IUIComponentVisitor`, `MetricsCollectorVisitor`, `DependencyValidatorVisitor`

## Сборка и запуск тестов

```bash
dotnet build
dotnet run
```

Вывод включает:
- Результаты по каждому модулю (задаче)
- Интеграционные раннеры
- Бенчмарки производительности (System.Diagnostics.Stopwatch)
- Итоговую статистику

## Бенчмарки

Бенчмарки реализованы через `System.Diagnostics.Stopwatch` (без BenchmarkDotNet, почему-то не грузился):
- Flyweight Factory — скорость создания стилей
- Proxy — накладные расходы на ленивую загрузку
- Chain of Responsibility — пропускная способность
- Iterator — скорость обхода дерева компонентов
