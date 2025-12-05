namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5330 =
    | Foo of Foo5329
    | Bar

[<RequireQualifiedAccess>]
module Foo5330 =
    let foo: Foo5330 = Foo5330.Foo Foo5329.foo

    let tryGetFoo (foo: Foo5330) : Foo5329 option =
        match foo with
        | Foo5330.Foo foo -> Some foo
        | Foo5330.Bar -> None
