namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5535 =
    | Foo of Foo5534
    | Bar

[<RequireQualifiedAccess>]
module Foo5535 =
    let foo: Foo5535 = Foo5535.Foo Foo5534.foo

    let tryGetFoo (foo: Foo5535) : Foo5534 option =
        match foo with
        | Foo5535.Foo foo -> Some foo
        | Foo5535.Bar -> None
