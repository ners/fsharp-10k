namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9113 =
    | Foo of Foo9112
    | Bar

[<RequireQualifiedAccess>]
module Foo9113 =
    let foo: Foo9113 = Foo9113.Foo Foo9112.foo

    let tryGetFoo (foo: Foo9113) : Foo9112 option =
        match foo with
        | Foo9113.Foo foo -> Some foo
        | Foo9113.Bar -> None
