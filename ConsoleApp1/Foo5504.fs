namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5504 =
    | Foo of Foo5503
    | Bar

[<RequireQualifiedAccess>]
module Foo5504 =
    let foo: Foo5504 = Foo5504.Foo Foo5503.foo

    let tryGetFoo (foo: Foo5504) : Foo5503 option =
        match foo with
        | Foo5504.Foo foo -> Some foo
        | Foo5504.Bar -> None
