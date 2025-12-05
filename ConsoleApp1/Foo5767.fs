namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5767 =
    | Foo of Foo5766
    | Bar

[<RequireQualifiedAccess>]
module Foo5767 =
    let foo: Foo5767 = Foo5767.Foo Foo5766.foo

    let tryGetFoo (foo: Foo5767) : Foo5766 option =
        match foo with
        | Foo5767.Foo foo -> Some foo
        | Foo5767.Bar -> None
