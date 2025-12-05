namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6599 =
    | Foo of Foo6598
    | Bar

[<RequireQualifiedAccess>]
module Foo6599 =
    let foo: Foo6599 = Foo6599.Foo Foo6598.foo

    let tryGetFoo (foo: Foo6599) : Foo6598 option =
        match foo with
        | Foo6599.Foo foo -> Some foo
        | Foo6599.Bar -> None
