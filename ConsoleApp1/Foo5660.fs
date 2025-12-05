namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5660 =
    | Foo of Foo5659
    | Bar

[<RequireQualifiedAccess>]
module Foo5660 =
    let foo: Foo5660 = Foo5660.Foo Foo5659.foo

    let tryGetFoo (foo: Foo5660) : Foo5659 option =
        match foo with
        | Foo5660.Foo foo -> Some foo
        | Foo5660.Bar -> None
