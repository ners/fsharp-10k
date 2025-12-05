namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1795 =
    | Foo of Foo1794
    | Bar

[<RequireQualifiedAccess>]
module Foo1795 =
    let foo: Foo1795 = Foo1795.Foo Foo1794.foo

    let tryGetFoo (foo: Foo1795) : Foo1794 option =
        match foo with
        | Foo1795.Foo foo -> Some foo
        | Foo1795.Bar -> None
