namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4389 =
    | Foo of Foo4388
    | Bar

[<RequireQualifiedAccess>]
module Foo4389 =
    let foo: Foo4389 = Foo4389.Foo Foo4388.foo

    let tryGetFoo (foo: Foo4389) : Foo4388 option =
        match foo with
        | Foo4389.Foo foo -> Some foo
        | Foo4389.Bar -> None
