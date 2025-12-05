namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5487 =
    | Foo of Foo5486
    | Bar

[<RequireQualifiedAccess>]
module Foo5487 =
    let foo: Foo5487 = Foo5487.Foo Foo5486.foo

    let tryGetFoo (foo: Foo5487) : Foo5486 option =
        match foo with
        | Foo5487.Foo foo -> Some foo
        | Foo5487.Bar -> None
