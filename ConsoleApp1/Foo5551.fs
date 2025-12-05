namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5551 =
    | Foo of Foo5550
    | Bar

[<RequireQualifiedAccess>]
module Foo5551 =
    let foo: Foo5551 = Foo5551.Foo Foo5550.foo

    let tryGetFoo (foo: Foo5551) : Foo5550 option =
        match foo with
        | Foo5551.Foo foo -> Some foo
        | Foo5551.Bar -> None
