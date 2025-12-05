namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2695 =
    | Foo of Foo2694
    | Bar

[<RequireQualifiedAccess>]
module Foo2695 =
    let foo: Foo2695 = Foo2695.Foo Foo2694.foo

    let tryGetFoo (foo: Foo2695) : Foo2694 option =
        match foo with
        | Foo2695.Foo foo -> Some foo
        | Foo2695.Bar -> None
