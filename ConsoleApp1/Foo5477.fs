namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5477 =
    | Foo of Foo5476
    | Bar

[<RequireQualifiedAccess>]
module Foo5477 =
    let foo: Foo5477 = Foo5477.Foo Foo5476.foo

    let tryGetFoo (foo: Foo5477) : Foo5476 option =
        match foo with
        | Foo5477.Foo foo -> Some foo
        | Foo5477.Bar -> None
