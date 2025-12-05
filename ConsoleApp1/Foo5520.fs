namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5520 =
    | Foo of Foo5519
    | Bar

[<RequireQualifiedAccess>]
module Foo5520 =
    let foo: Foo5520 = Foo5520.Foo Foo5519.foo

    let tryGetFoo (foo: Foo5520) : Foo5519 option =
        match foo with
        | Foo5520.Foo foo -> Some foo
        | Foo5520.Bar -> None
