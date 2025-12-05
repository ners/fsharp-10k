namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2664 =
    | Foo of Foo2663
    | Bar

[<RequireQualifiedAccess>]
module Foo2664 =
    let foo: Foo2664 = Foo2664.Foo Foo2663.foo

    let tryGetFoo (foo: Foo2664) : Foo2663 option =
        match foo with
        | Foo2664.Foo foo -> Some foo
        | Foo2664.Bar -> None
