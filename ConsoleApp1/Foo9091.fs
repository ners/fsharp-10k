namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9091 =
    | Foo of Foo9090
    | Bar

[<RequireQualifiedAccess>]
module Foo9091 =
    let foo: Foo9091 = Foo9091.Foo Foo9090.foo

    let tryGetFoo (foo: Foo9091) : Foo9090 option =
        match foo with
        | Foo9091.Foo foo -> Some foo
        | Foo9091.Bar -> None
