namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5324 =
    | Foo of Foo5323
    | Bar

[<RequireQualifiedAccess>]
module Foo5324 =
    let foo: Foo5324 = Foo5324.Foo Foo5323.foo

    let tryGetFoo (foo: Foo5324) : Foo5323 option =
        match foo with
        | Foo5324.Foo foo -> Some foo
        | Foo5324.Bar -> None
