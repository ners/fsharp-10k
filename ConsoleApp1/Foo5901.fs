namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5901 =
    | Foo of Foo5900
    | Bar

[<RequireQualifiedAccess>]
module Foo5901 =
    let foo: Foo5901 = Foo5901.Foo Foo5900.foo

    let tryGetFoo (foo: Foo5901) : Foo5900 option =
        match foo with
        | Foo5901.Foo foo -> Some foo
        | Foo5901.Bar -> None
