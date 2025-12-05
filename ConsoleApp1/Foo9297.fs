namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9297 =
    | Foo of Foo9296
    | Bar

[<RequireQualifiedAccess>]
module Foo9297 =
    let foo: Foo9297 = Foo9297.Foo Foo9296.foo

    let tryGetFoo (foo: Foo9297) : Foo9296 option =
        match foo with
        | Foo9297.Foo foo -> Some foo
        | Foo9297.Bar -> None
