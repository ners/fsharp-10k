namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9339 =
    | Foo of Foo9338
    | Bar

[<RequireQualifiedAccess>]
module Foo9339 =
    let foo: Foo9339 = Foo9339.Foo Foo9338.foo

    let tryGetFoo (foo: Foo9339) : Foo9338 option =
        match foo with
        | Foo9339.Foo foo -> Some foo
        | Foo9339.Bar -> None
