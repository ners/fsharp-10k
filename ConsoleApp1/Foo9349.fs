namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9349 =
    | Foo of Foo9348
    | Bar

[<RequireQualifiedAccess>]
module Foo9349 =
    let foo: Foo9349 = Foo9349.Foo Foo9348.foo

    let tryGetFoo (foo: Foo9349) : Foo9348 option =
        match foo with
        | Foo9349.Foo foo -> Some foo
        | Foo9349.Bar -> None
