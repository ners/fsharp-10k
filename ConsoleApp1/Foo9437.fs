namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9437 =
    | Foo of Foo9436
    | Bar

[<RequireQualifiedAccess>]
module Foo9437 =
    let foo: Foo9437 = Foo9437.Foo Foo9436.foo

    let tryGetFoo (foo: Foo9437) : Foo9436 option =
        match foo with
        | Foo9437.Foo foo -> Some foo
        | Foo9437.Bar -> None
