namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9340 =
    | Foo of Foo9339
    | Bar

[<RequireQualifiedAccess>]
module Foo9340 =
    let foo: Foo9340 = Foo9340.Foo Foo9339.foo

    let tryGetFoo (foo: Foo9340) : Foo9339 option =
        match foo with
        | Foo9340.Foo foo -> Some foo
        | Foo9340.Bar -> None
