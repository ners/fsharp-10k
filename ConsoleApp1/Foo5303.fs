namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5303 =
    | Foo of Foo5302
    | Bar

[<RequireQualifiedAccess>]
module Foo5303 =
    let foo: Foo5303 = Foo5303.Foo Foo5302.foo

    let tryGetFoo (foo: Foo5303) : Foo5302 option =
        match foo with
        | Foo5303.Foo foo -> Some foo
        | Foo5303.Bar -> None
