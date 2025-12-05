namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6657 =
    | Foo of Foo6656
    | Bar

[<RequireQualifiedAccess>]
module Foo6657 =
    let foo: Foo6657 = Foo6657.Foo Foo6656.foo

    let tryGetFoo (foo: Foo6657) : Foo6656 option =
        match foo with
        | Foo6657.Foo foo -> Some foo
        | Foo6657.Bar -> None
