namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5761 =
    | Foo of Foo5760
    | Bar

[<RequireQualifiedAccess>]
module Foo5761 =
    let foo: Foo5761 = Foo5761.Foo Foo5760.foo

    let tryGetFoo (foo: Foo5761) : Foo5760 option =
        match foo with
        | Foo5761.Foo foo -> Some foo
        | Foo5761.Bar -> None
