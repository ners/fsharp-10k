namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9996 =
    | Foo of Foo9995
    | Bar

[<RequireQualifiedAccess>]
module Foo9996 =
    let foo: Foo9996 = Foo9996.Foo Foo9995.foo

    let tryGetFoo (foo: Foo9996) : Foo9995 option =
        match foo with
        | Foo9996.Foo foo -> Some foo
        | Foo9996.Bar -> None
