namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5802 =
    | Foo of Foo5801
    | Bar

[<RequireQualifiedAccess>]
module Foo5802 =
    let foo: Foo5802 = Foo5802.Foo Foo5801.foo

    let tryGetFoo (foo: Foo5802) : Foo5801 option =
        match foo with
        | Foo5802.Foo foo -> Some foo
        | Foo5802.Bar -> None
