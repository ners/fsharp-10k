namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9001 =
    | Foo of Foo9000
    | Bar

[<RequireQualifiedAccess>]
module Foo9001 =
    let foo: Foo9001 = Foo9001.Foo Foo9000.foo

    let tryGetFoo (foo: Foo9001) : Foo9000 option =
        match foo with
        | Foo9001.Foo foo -> Some foo
        | Foo9001.Bar -> None
