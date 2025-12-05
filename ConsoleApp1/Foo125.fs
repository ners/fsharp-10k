namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo125 =
    | Foo of Foo124
    | Bar

[<RequireQualifiedAccess>]
module Foo125 =
    let foo: Foo125 = Foo125.Foo Foo124.foo

    let tryGetFoo (foo: Foo125) : Foo124 option =
        match foo with
        | Foo125.Foo foo -> Some foo
        | Foo125.Bar -> None
