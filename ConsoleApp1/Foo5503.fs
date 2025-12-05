namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5503 =
    | Foo of Foo5502
    | Bar

[<RequireQualifiedAccess>]
module Foo5503 =
    let foo: Foo5503 = Foo5503.Foo Foo5502.foo

    let tryGetFoo (foo: Foo5503) : Foo5502 option =
        match foo with
        | Foo5503.Foo foo -> Some foo
        | Foo5503.Bar -> None
