namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4552 =
    | Foo of Foo4551
    | Bar

[<RequireQualifiedAccess>]
module Foo4552 =
    let foo: Foo4552 = Foo4552.Foo Foo4551.foo

    let tryGetFoo (foo: Foo4552) : Foo4551 option =
        match foo with
        | Foo4552.Foo foo -> Some foo
        | Foo4552.Bar -> None
