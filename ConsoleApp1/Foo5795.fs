namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5795 =
    | Foo of Foo5794
    | Bar

[<RequireQualifiedAccess>]
module Foo5795 =
    let foo: Foo5795 = Foo5795.Foo Foo5794.foo

    let tryGetFoo (foo: Foo5795) : Foo5794 option =
        match foo with
        | Foo5795.Foo foo -> Some foo
        | Foo5795.Bar -> None
