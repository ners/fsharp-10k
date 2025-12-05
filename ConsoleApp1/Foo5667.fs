namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5667 =
    | Foo of Foo5666
    | Bar

[<RequireQualifiedAccess>]
module Foo5667 =
    let foo: Foo5667 = Foo5667.Foo Foo5666.foo

    let tryGetFoo (foo: Foo5667) : Foo5666 option =
        match foo with
        | Foo5667.Foo foo -> Some foo
        | Foo5667.Bar -> None
