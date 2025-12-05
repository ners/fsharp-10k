namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1698 =
    | Foo of Foo1697
    | Bar

[<RequireQualifiedAccess>]
module Foo1698 =
    let foo: Foo1698 = Foo1698.Foo Foo1697.foo

    let tryGetFoo (foo: Foo1698) : Foo1697 option =
        match foo with
        | Foo1698.Foo foo -> Some foo
        | Foo1698.Bar -> None
