namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3545 =
    | Foo of Foo3544
    | Bar

[<RequireQualifiedAccess>]
module Foo3545 =
    let foo: Foo3545 = Foo3545.Foo Foo3544.foo

    let tryGetFoo (foo: Foo3545) : Foo3544 option =
        match foo with
        | Foo3545.Foo foo -> Some foo
        | Foo3545.Bar -> None
