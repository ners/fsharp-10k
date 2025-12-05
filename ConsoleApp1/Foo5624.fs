namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5624 =
    | Foo of Foo5623
    | Bar

[<RequireQualifiedAccess>]
module Foo5624 =
    let foo: Foo5624 = Foo5624.Foo Foo5623.foo

    let tryGetFoo (foo: Foo5624) : Foo5623 option =
        match foo with
        | Foo5624.Foo foo -> Some foo
        | Foo5624.Bar -> None
