namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4518 =
    | Foo of Foo4517
    | Bar

[<RequireQualifiedAccess>]
module Foo4518 =
    let foo: Foo4518 = Foo4518.Foo Foo4517.foo

    let tryGetFoo (foo: Foo4518) : Foo4517 option =
        match foo with
        | Foo4518.Foo foo -> Some foo
        | Foo4518.Bar -> None
