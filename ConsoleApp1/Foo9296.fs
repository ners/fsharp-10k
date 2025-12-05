namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9296 =
    | Foo of Foo9295
    | Bar

[<RequireQualifiedAccess>]
module Foo9296 =
    let foo: Foo9296 = Foo9296.Foo Foo9295.foo

    let tryGetFoo (foo: Foo9296) : Foo9295 option =
        match foo with
        | Foo9296.Foo foo -> Some foo
        | Foo9296.Bar -> None
