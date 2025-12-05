namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5803 =
    | Foo of Foo5802
    | Bar

[<RequireQualifiedAccess>]
module Foo5803 =
    let foo: Foo5803 = Foo5803.Foo Foo5802.foo

    let tryGetFoo (foo: Foo5803) : Foo5802 option =
        match foo with
        | Foo5803.Foo foo -> Some foo
        | Foo5803.Bar -> None
