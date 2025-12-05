namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9107 =
    | Foo of Foo9106
    | Bar

[<RequireQualifiedAccess>]
module Foo9107 =
    let foo: Foo9107 = Foo9107.Foo Foo9106.foo

    let tryGetFoo (foo: Foo9107) : Foo9106 option =
        match foo with
        | Foo9107.Foo foo -> Some foo
        | Foo9107.Bar -> None
