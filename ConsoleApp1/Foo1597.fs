namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1597 =
    | Foo of Foo1596
    | Bar

[<RequireQualifiedAccess>]
module Foo1597 =
    let foo: Foo1597 = Foo1597.Foo Foo1596.foo

    let tryGetFoo (foo: Foo1597) : Foo1596 option =
        match foo with
        | Foo1597.Foo foo -> Some foo
        | Foo1597.Bar -> None
