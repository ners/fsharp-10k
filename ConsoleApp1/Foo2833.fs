namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2833 =
    | Foo of Foo2832
    | Bar

[<RequireQualifiedAccess>]
module Foo2833 =
    let foo: Foo2833 = Foo2833.Foo Foo2832.foo

    let tryGetFoo (foo: Foo2833) : Foo2832 option =
        match foo with
        | Foo2833.Foo foo -> Some foo
        | Foo2833.Bar -> None
