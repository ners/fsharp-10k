namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5 =
    | Foo of Foo4
    | Bar

[<RequireQualifiedAccess>]
module Foo5 =
    let foo: Foo5 = Foo5.Foo Foo4.foo

    let tryGetFoo (foo: Foo5) : Foo4 option =
        match foo with
        | Foo5.Foo foo -> Some foo
        | Foo5.Bar -> None
