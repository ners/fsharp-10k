namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5368 =
    | Foo of Foo5367
    | Bar

[<RequireQualifiedAccess>]
module Foo5368 =
    let foo: Foo5368 = Foo5368.Foo Foo5367.foo

    let tryGetFoo (foo: Foo5368) : Foo5367 option =
        match foo with
        | Foo5368.Foo foo -> Some foo
        | Foo5368.Bar -> None
