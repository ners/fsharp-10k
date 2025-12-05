namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9088 =
    | Foo of Foo9087
    | Bar

[<RequireQualifiedAccess>]
module Foo9088 =
    let foo: Foo9088 = Foo9088.Foo Foo9087.foo

    let tryGetFoo (foo: Foo9088) : Foo9087 option =
        match foo with
        | Foo9088.Foo foo -> Some foo
        | Foo9088.Bar -> None
