namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9123 =
    | Foo of Foo9122
    | Bar

[<RequireQualifiedAccess>]
module Foo9123 =
    let foo: Foo9123 = Foo9123.Foo Foo9122.foo

    let tryGetFoo (foo: Foo9123) : Foo9122 option =
        match foo with
        | Foo9123.Foo foo -> Some foo
        | Foo9123.Bar -> None
