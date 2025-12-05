namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9552 =
    | Foo of Foo9551
    | Bar

[<RequireQualifiedAccess>]
module Foo9552 =
    let foo: Foo9552 = Foo9552.Foo Foo9551.foo

    let tryGetFoo (foo: Foo9552) : Foo9551 option =
        match foo with
        | Foo9552.Foo foo -> Some foo
        | Foo9552.Bar -> None
