namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9378 =
    | Foo of Foo9377
    | Bar

[<RequireQualifiedAccess>]
module Foo9378 =
    let foo: Foo9378 = Foo9378.Foo Foo9377.foo

    let tryGetFoo (foo: Foo9378) : Foo9377 option =
        match foo with
        | Foo9378.Foo foo -> Some foo
        | Foo9378.Bar -> None
