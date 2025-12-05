namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9370 =
    | Foo of Foo9369
    | Bar

[<RequireQualifiedAccess>]
module Foo9370 =
    let foo: Foo9370 = Foo9370.Foo Foo9369.foo

    let tryGetFoo (foo: Foo9370) : Foo9369 option =
        match foo with
        | Foo9370.Foo foo -> Some foo
        | Foo9370.Bar -> None
