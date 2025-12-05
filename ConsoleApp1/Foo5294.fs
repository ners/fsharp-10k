namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5294 =
    | Foo of Foo5293
    | Bar

[<RequireQualifiedAccess>]
module Foo5294 =
    let foo: Foo5294 = Foo5294.Foo Foo5293.foo

    let tryGetFoo (foo: Foo5294) : Foo5293 option =
        match foo with
        | Foo5294.Foo foo -> Some foo
        | Foo5294.Bar -> None
