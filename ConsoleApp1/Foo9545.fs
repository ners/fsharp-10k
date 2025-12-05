namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9545 =
    | Foo of Foo9544
    | Bar

[<RequireQualifiedAccess>]
module Foo9545 =
    let foo: Foo9545 = Foo9545.Foo Foo9544.foo

    let tryGetFoo (foo: Foo9545) : Foo9544 option =
        match foo with
        | Foo9545.Foo foo -> Some foo
        | Foo9545.Bar -> None
