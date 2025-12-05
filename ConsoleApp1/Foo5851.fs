namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5851 =
    | Foo of Foo5850
    | Bar

[<RequireQualifiedAccess>]
module Foo5851 =
    let foo: Foo5851 = Foo5851.Foo Foo5850.foo

    let tryGetFoo (foo: Foo5851) : Foo5850 option =
        match foo with
        | Foo5851.Foo foo -> Some foo
        | Foo5851.Bar -> None
