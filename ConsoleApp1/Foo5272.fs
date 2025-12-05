namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5272 =
    | Foo of Foo5271
    | Bar

[<RequireQualifiedAccess>]
module Foo5272 =
    let foo: Foo5272 = Foo5272.Foo Foo5271.foo

    let tryGetFoo (foo: Foo5272) : Foo5271 option =
        match foo with
        | Foo5272.Foo foo -> Some foo
        | Foo5272.Bar -> None
