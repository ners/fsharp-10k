namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5744 =
    | Foo of Foo5743
    | Bar

[<RequireQualifiedAccess>]
module Foo5744 =
    let foo: Foo5744 = Foo5744.Foo Foo5743.foo

    let tryGetFoo (foo: Foo5744) : Foo5743 option =
        match foo with
        | Foo5744.Foo foo -> Some foo
        | Foo5744.Bar -> None
