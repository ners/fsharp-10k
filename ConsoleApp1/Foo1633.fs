namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1633 =
    | Foo of Foo1632
    | Bar

[<RequireQualifiedAccess>]
module Foo1633 =
    let foo: Foo1633 = Foo1633.Foo Foo1632.foo

    let tryGetFoo (foo: Foo1633) : Foo1632 option =
        match foo with
        | Foo1633.Foo foo -> Some foo
        | Foo1633.Bar -> None
