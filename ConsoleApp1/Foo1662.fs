namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1662 =
    | Foo of Foo1661
    | Bar

[<RequireQualifiedAccess>]
module Foo1662 =
    let foo: Foo1662 = Foo1662.Foo Foo1661.foo

    let tryGetFoo (foo: Foo1662) : Foo1661 option =
        match foo with
        | Foo1662.Foo foo -> Some foo
        | Foo1662.Bar -> None
