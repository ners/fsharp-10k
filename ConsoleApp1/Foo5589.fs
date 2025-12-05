namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5589 =
    | Foo of Foo5588
    | Bar

[<RequireQualifiedAccess>]
module Foo5589 =
    let foo: Foo5589 = Foo5589.Foo Foo5588.foo

    let tryGetFoo (foo: Foo5589) : Foo5588 option =
        match foo with
        | Foo5589.Foo foo -> Some foo
        | Foo5589.Bar -> None
