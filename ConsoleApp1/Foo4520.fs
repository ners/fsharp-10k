namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4520 =
    | Foo of Foo4519
    | Bar

[<RequireQualifiedAccess>]
module Foo4520 =
    let foo: Foo4520 = Foo4520.Foo Foo4519.foo

    let tryGetFoo (foo: Foo4520) : Foo4519 option =
        match foo with
        | Foo4520.Foo foo -> Some foo
        | Foo4520.Bar -> None
