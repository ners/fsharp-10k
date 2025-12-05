namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5369 =
    | Foo of Foo5368
    | Bar

[<RequireQualifiedAccess>]
module Foo5369 =
    let foo: Foo5369 = Foo5369.Foo Foo5368.foo

    let tryGetFoo (foo: Foo5369) : Foo5368 option =
        match foo with
        | Foo5369.Foo foo -> Some foo
        | Foo5369.Bar -> None
