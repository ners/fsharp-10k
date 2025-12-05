namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo662 =
    | Foo of Foo661
    | Bar

[<RequireQualifiedAccess>]
module Foo662 =
    let foo: Foo662 = Foo662.Foo Foo661.foo

    let tryGetFoo (foo: Foo662) : Foo661 option =
        match foo with
        | Foo662.Foo foo -> Some foo
        | Foo662.Bar -> None
