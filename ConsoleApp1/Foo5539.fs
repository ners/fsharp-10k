namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5539 =
    | Foo of Foo5538
    | Bar

[<RequireQualifiedAccess>]
module Foo5539 =
    let foo: Foo5539 = Foo5539.Foo Foo5538.foo

    let tryGetFoo (foo: Foo5539) : Foo5538 option =
        match foo with
        | Foo5539.Foo foo -> Some foo
        | Foo5539.Bar -> None
