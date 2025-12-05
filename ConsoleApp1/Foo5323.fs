namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5323 =
    | Foo of Foo5322
    | Bar

[<RequireQualifiedAccess>]
module Foo5323 =
    let foo: Foo5323 = Foo5323.Foo Foo5322.foo

    let tryGetFoo (foo: Foo5323) : Foo5322 option =
        match foo with
        | Foo5323.Foo foo -> Some foo
        | Foo5323.Bar -> None
