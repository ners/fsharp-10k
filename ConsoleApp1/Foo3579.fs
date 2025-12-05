namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3579 =
    | Foo of Foo3578
    | Bar

[<RequireQualifiedAccess>]
module Foo3579 =
    let foo: Foo3579 = Foo3579.Foo Foo3578.foo

    let tryGetFoo (foo: Foo3579) : Foo3578 option =
        match foo with
        | Foo3579.Foo foo -> Some foo
        | Foo3579.Bar -> None
