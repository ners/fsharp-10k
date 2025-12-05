namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6476 =
    | Foo of Foo6475
    | Bar

[<RequireQualifiedAccess>]
module Foo6476 =
    let foo: Foo6476 = Foo6476.Foo Foo6475.foo

    let tryGetFoo (foo: Foo6476) : Foo6475 option =
        match foo with
        | Foo6476.Foo foo -> Some foo
        | Foo6476.Bar -> None
