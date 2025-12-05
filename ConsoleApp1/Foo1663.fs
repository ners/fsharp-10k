namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1663 =
    | Foo of Foo1662
    | Bar

[<RequireQualifiedAccess>]
module Foo1663 =
    let foo: Foo1663 = Foo1663.Foo Foo1662.foo

    let tryGetFoo (foo: Foo1663) : Foo1662 option =
        match foo with
        | Foo1663.Foo foo -> Some foo
        | Foo1663.Bar -> None
