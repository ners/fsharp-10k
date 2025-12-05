namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1648 =
    | Foo of Foo1647
    | Bar

[<RequireQualifiedAccess>]
module Foo1648 =
    let foo: Foo1648 = Foo1648.Foo Foo1647.foo

    let tryGetFoo (foo: Foo1648) : Foo1647 option =
        match foo with
        | Foo1648.Foo foo -> Some foo
        | Foo1648.Bar -> None
