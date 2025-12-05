namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1695 =
    | Foo of Foo1694
    | Bar

[<RequireQualifiedAccess>]
module Foo1695 =
    let foo: Foo1695 = Foo1695.Foo Foo1694.foo

    let tryGetFoo (foo: Foo1695) : Foo1694 option =
        match foo with
        | Foo1695.Foo foo -> Some foo
        | Foo1695.Bar -> None
