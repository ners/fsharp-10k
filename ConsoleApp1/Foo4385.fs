namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4385 =
    | Foo of Foo4384
    | Bar

[<RequireQualifiedAccess>]
module Foo4385 =
    let foo: Foo4385 = Foo4385.Foo Foo4384.foo

    let tryGetFoo (foo: Foo4385) : Foo4384 option =
        match foo with
        | Foo4385.Foo foo -> Some foo
        | Foo4385.Bar -> None
