namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1634 =
    | Foo of Foo1633
    | Bar

[<RequireQualifiedAccess>]
module Foo1634 =
    let foo: Foo1634 = Foo1634.Foo Foo1633.foo

    let tryGetFoo (foo: Foo1634) : Foo1633 option =
        match foo with
        | Foo1634.Foo foo -> Some foo
        | Foo1634.Bar -> None
