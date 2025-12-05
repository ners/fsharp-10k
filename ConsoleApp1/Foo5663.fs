namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5663 =
    | Foo of Foo5662
    | Bar

[<RequireQualifiedAccess>]
module Foo5663 =
    let foo: Foo5663 = Foo5663.Foo Foo5662.foo

    let tryGetFoo (foo: Foo5663) : Foo5662 option =
        match foo with
        | Foo5663.Foo foo -> Some foo
        | Foo5663.Bar -> None
