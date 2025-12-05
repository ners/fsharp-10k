namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4464 =
    | Foo of Foo4463
    | Bar

[<RequireQualifiedAccess>]
module Foo4464 =
    let foo: Foo4464 = Foo4464.Foo Foo4463.foo

    let tryGetFoo (foo: Foo4464) : Foo4463 option =
        match foo with
        | Foo4464.Foo foo -> Some foo
        | Foo4464.Bar -> None
