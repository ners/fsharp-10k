namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5279 =
    | Foo of Foo5278
    | Bar

[<RequireQualifiedAccess>]
module Foo5279 =
    let foo: Foo5279 = Foo5279.Foo Foo5278.foo

    let tryGetFoo (foo: Foo5279) : Foo5278 option =
        match foo with
        | Foo5279.Foo foo -> Some foo
        | Foo5279.Bar -> None
