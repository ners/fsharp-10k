namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9083 =
    | Foo of Foo9082
    | Bar

[<RequireQualifiedAccess>]
module Foo9083 =
    let foo: Foo9083 = Foo9083.Foo Foo9082.foo

    let tryGetFoo (foo: Foo9083) : Foo9082 option =
        match foo with
        | Foo9083.Foo foo -> Some foo
        | Foo9083.Bar -> None
