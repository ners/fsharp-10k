namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5590 =
    | Foo of Foo5589
    | Bar

[<RequireQualifiedAccess>]
module Foo5590 =
    let foo: Foo5590 = Foo5590.Foo Foo5589.foo

    let tryGetFoo (foo: Foo5590) : Foo5589 option =
        match foo with
        | Foo5590.Foo foo -> Some foo
        | Foo5590.Bar -> None
