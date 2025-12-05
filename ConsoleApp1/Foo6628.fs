namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6628 =
    | Foo of Foo6627
    | Bar

[<RequireQualifiedAccess>]
module Foo6628 =
    let foo: Foo6628 = Foo6628.Foo Foo6627.foo

    let tryGetFoo (foo: Foo6628) : Foo6627 option =
        match foo with
        | Foo6628.Foo foo -> Some foo
        | Foo6628.Bar -> None
