namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4358 =
    | Foo of Foo4357
    | Bar

[<RequireQualifiedAccess>]
module Foo4358 =
    let foo: Foo4358 = Foo4358.Foo Foo4357.foo

    let tryGetFoo (foo: Foo4358) : Foo4357 option =
        match foo with
        | Foo4358.Foo foo -> Some foo
        | Foo4358.Bar -> None
