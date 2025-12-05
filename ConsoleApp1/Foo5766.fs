namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5766 =
    | Foo of Foo5765
    | Bar

[<RequireQualifiedAccess>]
module Foo5766 =
    let foo: Foo5766 = Foo5766.Foo Foo5765.foo

    let tryGetFoo (foo: Foo5766) : Foo5765 option =
        match foo with
        | Foo5766.Foo foo -> Some foo
        | Foo5766.Bar -> None
