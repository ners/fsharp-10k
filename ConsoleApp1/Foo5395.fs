namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5395 =
    | Foo of Foo5394
    | Bar

[<RequireQualifiedAccess>]
module Foo5395 =
    let foo: Foo5395 = Foo5395.Foo Foo5394.foo

    let tryGetFoo (foo: Foo5395) : Foo5394 option =
        match foo with
        | Foo5395.Foo foo -> Some foo
        | Foo5395.Bar -> None
