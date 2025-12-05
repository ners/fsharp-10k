namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5304 =
    | Foo of Foo5303
    | Bar

[<RequireQualifiedAccess>]
module Foo5304 =
    let foo: Foo5304 = Foo5304.Foo Foo5303.foo

    let tryGetFoo (foo: Foo5304) : Foo5303 option =
        match foo with
        | Foo5304.Foo foo -> Some foo
        | Foo5304.Bar -> None
