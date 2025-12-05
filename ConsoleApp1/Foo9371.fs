namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9371 =
    | Foo of Foo9370
    | Bar

[<RequireQualifiedAccess>]
module Foo9371 =
    let foo: Foo9371 = Foo9371.Foo Foo9370.foo

    let tryGetFoo (foo: Foo9371) : Foo9370 option =
        match foo with
        | Foo9371.Foo foo -> Some foo
        | Foo9371.Bar -> None
