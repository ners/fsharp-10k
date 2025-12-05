namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5717 =
    | Foo of Foo5716
    | Bar

[<RequireQualifiedAccess>]
module Foo5717 =
    let foo: Foo5717 = Foo5717.Foo Foo5716.foo

    let tryGetFoo (foo: Foo5717) : Foo5716 option =
        match foo with
        | Foo5717.Foo foo -> Some foo
        | Foo5717.Bar -> None
