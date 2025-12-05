namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9298 =
    | Foo of Foo9297
    | Bar

[<RequireQualifiedAccess>]
module Foo9298 =
    let foo: Foo9298 = Foo9298.Foo Foo9297.foo

    let tryGetFoo (foo: Foo9298) : Foo9297 option =
        match foo with
        | Foo9298.Foo foo -> Some foo
        | Foo9298.Bar -> None
