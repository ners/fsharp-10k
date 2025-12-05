namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9243 =
    | Foo of Foo9242
    | Bar

[<RequireQualifiedAccess>]
module Foo9243 =
    let foo: Foo9243 = Foo9243.Foo Foo9242.foo

    let tryGetFoo (foo: Foo9243) : Foo9242 option =
        match foo with
        | Foo9243.Foo foo -> Some foo
        | Foo9243.Bar -> None
