namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9127 =
    | Foo of Foo9126
    | Bar

[<RequireQualifiedAccess>]
module Foo9127 =
    let foo: Foo9127 = Foo9127.Foo Foo9126.foo

    let tryGetFoo (foo: Foo9127) : Foo9126 option =
        match foo with
        | Foo9127.Foo foo -> Some foo
        | Foo9127.Bar -> None
