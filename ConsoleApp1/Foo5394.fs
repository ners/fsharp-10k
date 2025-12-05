namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5394 =
    | Foo of Foo5393
    | Bar

[<RequireQualifiedAccess>]
module Foo5394 =
    let foo: Foo5394 = Foo5394.Foo Foo5393.foo

    let tryGetFoo (foo: Foo5394) : Foo5393 option =
        match foo with
        | Foo5394.Foo foo -> Some foo
        | Foo5394.Bar -> None
