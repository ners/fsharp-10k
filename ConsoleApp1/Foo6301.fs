namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6301 =
    | Foo of Foo6300
    | Bar

[<RequireQualifiedAccess>]
module Foo6301 =
    let foo: Foo6301 = Foo6301.Foo Foo6300.foo

    let tryGetFoo (foo: Foo6301) : Foo6300 option =
        match foo with
        | Foo6301.Foo foo -> Some foo
        | Foo6301.Bar -> None
