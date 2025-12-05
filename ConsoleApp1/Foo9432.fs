namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9432 =
    | Foo of Foo9431
    | Bar

[<RequireQualifiedAccess>]
module Foo9432 =
    let foo: Foo9432 = Foo9432.Foo Foo9431.foo

    let tryGetFoo (foo: Foo9432) : Foo9431 option =
        match foo with
        | Foo9432.Foo foo -> Some foo
        | Foo9432.Bar -> None
