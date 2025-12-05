namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9305 =
    | Foo of Foo9304
    | Bar

[<RequireQualifiedAccess>]
module Foo9305 =
    let foo: Foo9305 = Foo9305.Foo Foo9304.foo

    let tryGetFoo (foo: Foo9305) : Foo9304 option =
        match foo with
        | Foo9305.Foo foo -> Some foo
        | Foo9305.Bar -> None
