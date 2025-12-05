namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9045 =
    | Foo of Foo9044
    | Bar

[<RequireQualifiedAccess>]
module Foo9045 =
    let foo: Foo9045 = Foo9045.Foo Foo9044.foo

    let tryGetFoo (foo: Foo9045) : Foo9044 option =
        match foo with
        | Foo9045.Foo foo -> Some foo
        | Foo9045.Bar -> None
