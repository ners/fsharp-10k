namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5367 =
    | Foo of Foo5366
    | Bar

[<RequireQualifiedAccess>]
module Foo5367 =
    let foo: Foo5367 = Foo5367.Foo Foo5366.foo

    let tryGetFoo (foo: Foo5367) : Foo5366 option =
        match foo with
        | Foo5367.Foo foo -> Some foo
        | Foo5367.Bar -> None
