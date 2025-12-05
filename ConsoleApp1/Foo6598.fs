namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6598 =
    | Foo of Foo6597
    | Bar

[<RequireQualifiedAccess>]
module Foo6598 =
    let foo: Foo6598 = Foo6598.Foo Foo6597.foo

    let tryGetFoo (foo: Foo6598) : Foo6597 option =
        match foo with
        | Foo6598.Foo foo -> Some foo
        | Foo6598.Bar -> None
