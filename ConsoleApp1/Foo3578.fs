namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3578 =
    | Foo of Foo3577
    | Bar

[<RequireQualifiedAccess>]
module Foo3578 =
    let foo: Foo3578 = Foo3578.Foo Foo3577.foo

    let tryGetFoo (foo: Foo3578) : Foo3577 option =
        match foo with
        | Foo3578.Foo foo -> Some foo
        | Foo3578.Bar -> None
