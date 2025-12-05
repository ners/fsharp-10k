namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9242 =
    | Foo of Foo9241
    | Bar

[<RequireQualifiedAccess>]
module Foo9242 =
    let foo: Foo9242 = Foo9242.Foo Foo9241.foo

    let tryGetFoo (foo: Foo9242) : Foo9241 option =
        match foo with
        | Foo9242.Foo foo -> Some foo
        | Foo9242.Bar -> None
