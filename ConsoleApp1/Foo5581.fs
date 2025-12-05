namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5581 =
    | Foo of Foo5580
    | Bar

[<RequireQualifiedAccess>]
module Foo5581 =
    let foo: Foo5581 = Foo5581.Foo Foo5580.foo

    let tryGetFoo (foo: Foo5581) : Foo5580 option =
        match foo with
        | Foo5581.Foo foo -> Some foo
        | Foo5581.Bar -> None
