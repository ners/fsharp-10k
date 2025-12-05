namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9493 =
    | Foo of Foo9492
    | Bar

[<RequireQualifiedAccess>]
module Foo9493 =
    let foo: Foo9493 = Foo9493.Foo Foo9492.foo

    let tryGetFoo (foo: Foo9493) : Foo9492 option =
        match foo with
        | Foo9493.Foo foo -> Some foo
        | Foo9493.Bar -> None
