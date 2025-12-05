namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5501 =
    | Foo of Foo5500
    | Bar

[<RequireQualifiedAccess>]
module Foo5501 =
    let foo: Foo5501 = Foo5501.Foo Foo5500.foo

    let tryGetFoo (foo: Foo5501) : Foo5500 option =
        match foo with
        | Foo5501.Foo foo -> Some foo
        | Foo5501.Bar -> None
