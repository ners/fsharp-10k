namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5113 =
    | Foo of Foo5112
    | Bar

[<RequireQualifiedAccess>]
module Foo5113 =
    let foo: Foo5113 = Foo5113.Foo Foo5112.foo

    let tryGetFoo (foo: Foo5113) : Foo5112 option =
        match foo with
        | Foo5113.Foo foo -> Some foo
        | Foo5113.Bar -> None
