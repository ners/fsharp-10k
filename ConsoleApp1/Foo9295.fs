namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9295 =
    | Foo of Foo9294
    | Bar

[<RequireQualifiedAccess>]
module Foo9295 =
    let foo: Foo9295 = Foo9295.Foo Foo9294.foo

    let tryGetFoo (foo: Foo9295) : Foo9294 option =
        match foo with
        | Foo9295.Foo foo -> Some foo
        | Foo9295.Bar -> None
