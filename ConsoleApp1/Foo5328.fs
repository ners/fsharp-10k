namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5328 =
    | Foo of Foo5327
    | Bar

[<RequireQualifiedAccess>]
module Foo5328 =
    let foo: Foo5328 = Foo5328.Foo Foo5327.foo

    let tryGetFoo (foo: Foo5328) : Foo5327 option =
        match foo with
        | Foo5328.Foo foo -> Some foo
        | Foo5328.Bar -> None
