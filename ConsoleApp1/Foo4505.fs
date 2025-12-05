namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4505 =
    | Foo of Foo4504
    | Bar

[<RequireQualifiedAccess>]
module Foo4505 =
    let foo: Foo4505 = Foo4505.Foo Foo4504.foo

    let tryGetFoo (foo: Foo4505) : Foo4504 option =
        match foo with
        | Foo4505.Foo foo -> Some foo
        | Foo4505.Bar -> None
