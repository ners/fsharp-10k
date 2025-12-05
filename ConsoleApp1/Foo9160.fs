namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9160 =
    | Foo of Foo9159
    | Bar

[<RequireQualifiedAccess>]
module Foo9160 =
    let foo: Foo9160 = Foo9160.Foo Foo9159.foo

    let tryGetFoo (foo: Foo9160) : Foo9159 option =
        match foo with
        | Foo9160.Foo foo -> Some foo
        | Foo9160.Bar -> None
