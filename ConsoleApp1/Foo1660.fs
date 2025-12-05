namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1660 =
    | Foo of Foo1659
    | Bar

[<RequireQualifiedAccess>]
module Foo1660 =
    let foo: Foo1660 = Foo1660.Foo Foo1659.foo

    let tryGetFoo (foo: Foo1660) : Foo1659 option =
        match foo with
        | Foo1660.Foo foo -> Some foo
        | Foo1660.Bar -> None
