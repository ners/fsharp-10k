namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5566 =
    | Foo of Foo5565
    | Bar

[<RequireQualifiedAccess>]
module Foo5566 =
    let foo: Foo5566 = Foo5566.Foo Foo5565.foo

    let tryGetFoo (foo: Foo5566) : Foo5565 option =
        match foo with
        | Foo5566.Foo foo -> Some foo
        | Foo5566.Bar -> None
