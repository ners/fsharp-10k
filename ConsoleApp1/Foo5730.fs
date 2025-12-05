namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5730 =
    | Foo of Foo5729
    | Bar

[<RequireQualifiedAccess>]
module Foo5730 =
    let foo: Foo5730 = Foo5730.Foo Foo5729.foo

    let tryGetFoo (foo: Foo5730) : Foo5729 option =
        match foo with
        | Foo5730.Foo foo -> Some foo
        | Foo5730.Bar -> None
