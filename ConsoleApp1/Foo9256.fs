namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9256 =
    | Foo of Foo9255
    | Bar

[<RequireQualifiedAccess>]
module Foo9256 =
    let foo: Foo9256 = Foo9256.Foo Foo9255.foo

    let tryGetFoo (foo: Foo9256) : Foo9255 option =
        match foo with
        | Foo9256.Foo foo -> Some foo
        | Foo9256.Bar -> None
