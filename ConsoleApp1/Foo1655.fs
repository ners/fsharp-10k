namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1655 =
    | Foo of Foo1654
    | Bar

[<RequireQualifiedAccess>]
module Foo1655 =
    let foo: Foo1655 = Foo1655.Foo Foo1654.foo

    let tryGetFoo (foo: Foo1655) : Foo1654 option =
        match foo with
        | Foo1655.Foo foo -> Some foo
        | Foo1655.Bar -> None
