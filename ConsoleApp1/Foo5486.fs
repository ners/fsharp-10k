namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5486 =
    | Foo of Foo5485
    | Bar

[<RequireQualifiedAccess>]
module Foo5486 =
    let foo: Foo5486 = Foo5486.Foo Foo5485.foo

    let tryGetFoo (foo: Foo5486) : Foo5485 option =
        match foo with
        | Foo5486.Foo foo -> Some foo
        | Foo5486.Bar -> None
