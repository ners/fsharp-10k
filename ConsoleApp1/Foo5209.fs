namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5209 =
    | Foo of Foo5208
    | Bar

[<RequireQualifiedAccess>]
module Foo5209 =
    let foo: Foo5209 = Foo5209.Foo Foo5208.foo

    let tryGetFoo (foo: Foo5209) : Foo5208 option =
        match foo with
        | Foo5209.Foo foo -> Some foo
        | Foo5209.Bar -> None
