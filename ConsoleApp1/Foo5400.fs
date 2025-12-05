namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5400 =
    | Foo of Foo5399
    | Bar

[<RequireQualifiedAccess>]
module Foo5400 =
    let foo: Foo5400 = Foo5400.Foo Foo5399.foo

    let tryGetFoo (foo: Foo5400) : Foo5399 option =
        match foo with
        | Foo5400.Foo foo -> Some foo
        | Foo5400.Bar -> None
