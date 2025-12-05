namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5664 =
    | Foo of Foo5663
    | Bar

[<RequireQualifiedAccess>]
module Foo5664 =
    let foo: Foo5664 = Foo5664.Foo Foo5663.foo

    let tryGetFoo (foo: Foo5664) : Foo5663 option =
        match foo with
        | Foo5664.Foo foo -> Some foo
        | Foo5664.Bar -> None
