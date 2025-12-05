namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9337 =
    | Foo of Foo9336
    | Bar

[<RequireQualifiedAccess>]
module Foo9337 =
    let foo: Foo9337 = Foo9337.Foo Foo9336.foo

    let tryGetFoo (foo: Foo9337) : Foo9336 option =
        match foo with
        | Foo9337.Foo foo -> Some foo
        | Foo9337.Bar -> None
