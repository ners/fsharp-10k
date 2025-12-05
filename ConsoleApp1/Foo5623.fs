namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5623 =
    | Foo of Foo5622
    | Bar

[<RequireQualifiedAccess>]
module Foo5623 =
    let foo: Foo5623 = Foo5623.Foo Foo5622.foo

    let tryGetFoo (foo: Foo5623) : Foo5622 option =
        match foo with
        | Foo5623.Foo foo -> Some foo
        | Foo5623.Bar -> None
