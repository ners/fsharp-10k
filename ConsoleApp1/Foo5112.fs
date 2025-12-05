namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5112 =
    | Foo of Foo5111
    | Bar

[<RequireQualifiedAccess>]
module Foo5112 =
    let foo: Foo5112 = Foo5112.Foo Foo5111.foo

    let tryGetFoo (foo: Foo5112) : Foo5111 option =
        match foo with
        | Foo5112.Foo foo -> Some foo
        | Foo5112.Bar -> None
