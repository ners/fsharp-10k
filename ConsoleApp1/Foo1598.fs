namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1598 =
    | Foo of Foo1597
    | Bar

[<RequireQualifiedAccess>]
module Foo1598 =
    let foo: Foo1598 = Foo1598.Foo Foo1597.foo

    let tryGetFoo (foo: Foo1598) : Foo1597 option =
        match foo with
        | Foo1598.Foo foo -> Some foo
        | Foo1598.Bar -> None
