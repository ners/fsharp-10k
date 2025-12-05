namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9841 =
    | Foo of Foo9840
    | Bar

[<RequireQualifiedAccess>]
module Foo9841 =
    let foo: Foo9841 = Foo9841.Foo Foo9840.foo

    let tryGetFoo (foo: Foo9841) : Foo9840 option =
        match foo with
        | Foo9841.Foo foo -> Some foo
        | Foo9841.Bar -> None
