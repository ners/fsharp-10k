namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5534 =
    | Foo of Foo5533
    | Bar

[<RequireQualifiedAccess>]
module Foo5534 =
    let foo: Foo5534 = Foo5534.Foo Foo5533.foo

    let tryGetFoo (foo: Foo5534) : Foo5533 option =
        match foo with
        | Foo5534.Foo foo -> Some foo
        | Foo5534.Bar -> None
