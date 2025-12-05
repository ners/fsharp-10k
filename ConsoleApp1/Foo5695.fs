namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5695 =
    | Foo of Foo5694
    | Bar

[<RequireQualifiedAccess>]
module Foo5695 =
    let foo: Foo5695 = Foo5695.Foo Foo5694.foo

    let tryGetFoo (foo: Foo5695) : Foo5694 option =
        match foo with
        | Foo5695.Foo foo -> Some foo
        | Foo5695.Bar -> None
