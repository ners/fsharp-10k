namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5411 =
    | Foo of Foo5410
    | Bar

[<RequireQualifiedAccess>]
module Foo5411 =
    let foo: Foo5411 = Foo5411.Foo Foo5410.foo

    let tryGetFoo (foo: Foo5411) : Foo5410 option =
        match foo with
        | Foo5411.Foo foo -> Some foo
        | Foo5411.Bar -> None
