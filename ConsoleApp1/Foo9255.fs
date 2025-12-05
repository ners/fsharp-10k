namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9255 =
    | Foo of Foo9254
    | Bar

[<RequireQualifiedAccess>]
module Foo9255 =
    let foo: Foo9255 = Foo9255.Foo Foo9254.foo

    let tryGetFoo (foo: Foo9255) : Foo9254 option =
        match foo with
        | Foo9255.Foo foo -> Some foo
        | Foo9255.Bar -> None
