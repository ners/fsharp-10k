namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1627 =
    | Foo of Foo1626
    | Bar

[<RequireQualifiedAccess>]
module Foo1627 =
    let foo: Foo1627 = Foo1627.Foo Foo1626.foo

    let tryGetFoo (foo: Foo1627) : Foo1626 option =
        match foo with
        | Foo1627.Foo foo -> Some foo
        | Foo1627.Bar -> None
