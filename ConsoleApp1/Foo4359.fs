namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4359 =
    | Foo of Foo4358
    | Bar

[<RequireQualifiedAccess>]
module Foo4359 =
    let foo: Foo4359 = Foo4359.Foo Foo4358.foo

    let tryGetFoo (foo: Foo4359) : Foo4358 option =
        match foo with
        | Foo4359.Foo foo -> Some foo
        | Foo4359.Bar -> None
