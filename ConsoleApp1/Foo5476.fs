namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5476 =
    | Foo of Foo5475
    | Bar

[<RequireQualifiedAccess>]
module Foo5476 =
    let foo: Foo5476 = Foo5476.Foo Foo5475.foo

    let tryGetFoo (foo: Foo5476) : Foo5475 option =
        match foo with
        | Foo5476.Foo foo -> Some foo
        | Foo5476.Bar -> None
