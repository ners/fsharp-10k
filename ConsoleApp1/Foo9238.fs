namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9238 =
    | Foo of Foo9237
    | Bar

[<RequireQualifiedAccess>]
module Foo9238 =
    let foo: Foo9238 = Foo9238.Foo Foo9237.foo

    let tryGetFoo (foo: Foo9238) : Foo9237 option =
        match foo with
        | Foo9238.Foo foo -> Some foo
        | Foo9238.Bar -> None
