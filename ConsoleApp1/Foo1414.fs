namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1414 =
    | Foo of Foo1413
    | Bar

[<RequireQualifiedAccess>]
module Foo1414 =
    let foo: Foo1414 = Foo1414.Foo Foo1413.foo

    let tryGetFoo (foo: Foo1414) : Foo1413 option =
        match foo with
        | Foo1414.Foo foo -> Some foo
        | Foo1414.Bar -> None
