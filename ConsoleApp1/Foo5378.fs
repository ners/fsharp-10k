namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5378 =
    | Foo of Foo5377
    | Bar

[<RequireQualifiedAccess>]
module Foo5378 =
    let foo: Foo5378 = Foo5378.Foo Foo5377.foo

    let tryGetFoo (foo: Foo5378) : Foo5377 option =
        match foo with
        | Foo5378.Foo foo -> Some foo
        | Foo5378.Bar -> None
