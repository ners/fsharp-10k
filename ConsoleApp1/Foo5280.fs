namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5280 =
    | Foo of Foo5279
    | Bar

[<RequireQualifiedAccess>]
module Foo5280 =
    let foo: Foo5280 = Foo5280.Foo Foo5279.foo

    let tryGetFoo (foo: Foo5280) : Foo5279 option =
        match foo with
        | Foo5280.Foo foo -> Some foo
        | Foo5280.Bar -> None
