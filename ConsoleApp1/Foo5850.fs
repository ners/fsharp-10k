namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5850 =
    | Foo of Foo5849
    | Bar

[<RequireQualifiedAccess>]
module Foo5850 =
    let foo: Foo5850 = Foo5850.Foo Foo5849.foo

    let tryGetFoo (foo: Foo5850) : Foo5849 option =
        match foo with
        | Foo5850.Foo foo -> Some foo
        | Foo5850.Bar -> None
