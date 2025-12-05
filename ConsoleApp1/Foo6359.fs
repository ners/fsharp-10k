namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6359 =
    | Foo of Foo6358
    | Bar

[<RequireQualifiedAccess>]
module Foo6359 =
    let foo: Foo6359 = Foo6359.Foo Foo6358.foo

    let tryGetFoo (foo: Foo6359) : Foo6358 option =
        match foo with
        | Foo6359.Foo foo -> Some foo
        | Foo6359.Bar -> None
