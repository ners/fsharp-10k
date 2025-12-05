namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5830 =
    | Foo of Foo5829
    | Bar

[<RequireQualifiedAccess>]
module Foo5830 =
    let foo: Foo5830 = Foo5830.Foo Foo5829.foo

    let tryGetFoo (foo: Foo5830) : Foo5829 option =
        match foo with
        | Foo5830.Foo foo -> Some foo
        | Foo5830.Bar -> None
