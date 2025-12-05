namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5903 =
    | Foo of Foo5902
    | Bar

[<RequireQualifiedAccess>]
module Foo5903 =
    let foo: Foo5903 = Foo5903.Foo Foo5902.foo

    let tryGetFoo (foo: Foo5903) : Foo5902 option =
        match foo with
        | Foo5903.Foo foo -> Some foo
        | Foo5903.Bar -> None
