namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5518 =
    | Foo of Foo5517
    | Bar

[<RequireQualifiedAccess>]
module Foo5518 =
    let foo: Foo5518 = Foo5518.Foo Foo5517.foo

    let tryGetFoo (foo: Foo5518) : Foo5517 option =
        match foo with
        | Foo5518.Foo foo -> Some foo
        | Foo5518.Bar -> None
