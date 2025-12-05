namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5701 =
    | Foo of Foo5700
    | Bar

[<RequireQualifiedAccess>]
module Foo5701 =
    let foo: Foo5701 = Foo5701.Foo Foo5700.foo

    let tryGetFoo (foo: Foo5701) : Foo5700 option =
        match foo with
        | Foo5701.Foo foo -> Some foo
        | Foo5701.Bar -> None
