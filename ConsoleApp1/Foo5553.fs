namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5553 =
    | Foo of Foo5552
    | Bar

[<RequireQualifiedAccess>]
module Foo5553 =
    let foo: Foo5553 = Foo5553.Foo Foo5552.foo

    let tryGetFoo (foo: Foo5553) : Foo5552 option =
        match foo with
        | Foo5553.Foo foo -> Some foo
        | Foo5553.Bar -> None
