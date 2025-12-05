namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5301 =
    | Foo of Foo5300
    | Bar

[<RequireQualifiedAccess>]
module Foo5301 =
    let foo: Foo5301 = Foo5301.Foo Foo5300.foo

    let tryGetFoo (foo: Foo5301) : Foo5300 option =
        match foo with
        | Foo5301.Foo foo -> Some foo
        | Foo5301.Bar -> None
