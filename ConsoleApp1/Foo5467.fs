namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5467 =
    | Foo of Foo5466
    | Bar

[<RequireQualifiedAccess>]
module Foo5467 =
    let foo: Foo5467 = Foo5467.Foo Foo5466.foo

    let tryGetFoo (foo: Foo5467) : Foo5466 option =
        match foo with
        | Foo5467.Foo foo -> Some foo
        | Foo5467.Bar -> None
