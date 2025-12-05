namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5591 =
    | Foo of Foo5590
    | Bar

[<RequireQualifiedAccess>]
module Foo5591 =
    let foo: Foo5591 = Foo5591.Foo Foo5590.foo

    let tryGetFoo (foo: Foo5591) : Foo5590 option =
        match foo with
        | Foo5591.Foo foo -> Some foo
        | Foo5591.Bar -> None
