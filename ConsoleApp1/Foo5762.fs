namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5762 =
    | Foo of Foo5761
    | Bar

[<RequireQualifiedAccess>]
module Foo5762 =
    let foo: Foo5762 = Foo5762.Foo Foo5761.foo

    let tryGetFoo (foo: Foo5762) : Foo5761 option =
        match foo with
        | Foo5762.Foo foo -> Some foo
        | Foo5762.Bar -> None
