namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5468 =
    | Foo of Foo5467
    | Bar

[<RequireQualifiedAccess>]
module Foo5468 =
    let foo: Foo5468 = Foo5468.Foo Foo5467.foo

    let tryGetFoo (foo: Foo5468) : Foo5467 option =
        match foo with
        | Foo5468.Foo foo -> Some foo
        | Foo5468.Bar -> None
