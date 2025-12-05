namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5562 =
    | Foo of Foo5561
    | Bar

[<RequireQualifiedAccess>]
module Foo5562 =
    let foo: Foo5562 = Foo5562.Foo Foo5561.foo

    let tryGetFoo (foo: Foo5562) : Foo5561 option =
        match foo with
        | Foo5562.Foo foo -> Some foo
        | Foo5562.Bar -> None
