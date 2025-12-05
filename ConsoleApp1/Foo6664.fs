namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6664 =
    | Foo of Foo6663
    | Bar

[<RequireQualifiedAccess>]
module Foo6664 =
    let foo: Foo6664 = Foo6664.Foo Foo6663.foo

    let tryGetFoo (foo: Foo6664) : Foo6663 option =
        match foo with
        | Foo6664.Foo foo -> Some foo
        | Foo6664.Bar -> None
