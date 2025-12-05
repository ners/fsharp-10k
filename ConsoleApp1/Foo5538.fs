namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5538 =
    | Foo of Foo5537
    | Bar

[<RequireQualifiedAccess>]
module Foo5538 =
    let foo: Foo5538 = Foo5538.Foo Foo5537.foo

    let tryGetFoo (foo: Foo5538) : Foo5537 option =
        match foo with
        | Foo5538.Foo foo -> Some foo
        | Foo5538.Bar -> None
