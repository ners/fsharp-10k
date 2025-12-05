namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6500 =
    | Foo of Foo6499
    | Bar

[<RequireQualifiedAccess>]
module Foo6500 =
    let foo: Foo6500 = Foo6500.Foo Foo6499.foo

    let tryGetFoo (foo: Foo6500) : Foo6499 option =
        match foo with
        | Foo6500.Foo foo -> Some foo
        | Foo6500.Bar -> None
