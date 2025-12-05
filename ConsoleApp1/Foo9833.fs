namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9833 =
    | Foo of Foo9832
    | Bar

[<RequireQualifiedAccess>]
module Foo9833 =
    let foo: Foo9833 = Foo9833.Foo Foo9832.foo

    let tryGetFoo (foo: Foo9833) : Foo9832 option =
        match foo with
        | Foo9833.Foo foo -> Some foo
        | Foo9833.Bar -> None
