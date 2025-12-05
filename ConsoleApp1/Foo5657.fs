namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5657 =
    | Foo of Foo5656
    | Bar

[<RequireQualifiedAccess>]
module Foo5657 =
    let foo: Foo5657 = Foo5657.Foo Foo5656.foo

    let tryGetFoo (foo: Foo5657) : Foo5656 option =
        match foo with
        | Foo5657.Foo foo -> Some foo
        | Foo5657.Bar -> None
