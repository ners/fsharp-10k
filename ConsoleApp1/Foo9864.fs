namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9864 =
    | Foo of Foo9863
    | Bar

[<RequireQualifiedAccess>]
module Foo9864 =
    let foo: Foo9864 = Foo9864.Foo Foo9863.foo

    let tryGetFoo (foo: Foo9864) : Foo9863 option =
        match foo with
        | Foo9864.Foo foo -> Some foo
        | Foo9864.Bar -> None
