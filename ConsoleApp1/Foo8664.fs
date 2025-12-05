namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8664 =
    | Foo of Foo8663
    | Bar

[<RequireQualifiedAccess>]
module Foo8664 =
    let foo: Foo8664 = Foo8664.Foo Foo8663.foo

    let tryGetFoo (foo: Foo8664) : Foo8663 option =
        match foo with
        | Foo8664.Foo foo -> Some foo
        | Foo8664.Bar -> None
