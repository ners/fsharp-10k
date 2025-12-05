namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5644 =
    | Foo of Foo5643
    | Bar

[<RequireQualifiedAccess>]
module Foo5644 =
    let foo: Foo5644 = Foo5644.Foo Foo5643.foo

    let tryGetFoo (foo: Foo5644) : Foo5643 option =
        match foo with
        | Foo5644.Foo foo -> Some foo
        | Foo5644.Bar -> None
