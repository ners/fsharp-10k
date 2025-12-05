namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2545 =
    | Foo of Foo2544
    | Bar

[<RequireQualifiedAccess>]
module Foo2545 =
    let foo: Foo2545 = Foo2545.Foo Foo2544.foo

    let tryGetFoo (foo: Foo2545) : Foo2544 option =
        match foo with
        | Foo2545.Foo foo -> Some foo
        | Foo2545.Bar -> None
