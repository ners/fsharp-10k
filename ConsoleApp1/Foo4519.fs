namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4519 =
    | Foo of Foo4518
    | Bar

[<RequireQualifiedAccess>]
module Foo4519 =
    let foo: Foo4519 = Foo4519.Foo Foo4518.foo

    let tryGetFoo (foo: Foo4519) : Foo4518 option =
        match foo with
        | Foo4519.Foo foo -> Some foo
        | Foo4519.Bar -> None
