namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9396 =
    | Foo of Foo9395
    | Bar

[<RequireQualifiedAccess>]
module Foo9396 =
    let foo: Foo9396 = Foo9396.Foo Foo9395.foo

    let tryGetFoo (foo: Foo9396) : Foo9395 option =
        match foo with
        | Foo9396.Foo foo -> Some foo
        | Foo9396.Bar -> None
