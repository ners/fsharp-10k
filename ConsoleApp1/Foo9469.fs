namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9469 =
    | Foo of Foo9468
    | Bar

[<RequireQualifiedAccess>]
module Foo9469 =
    let foo: Foo9469 = Foo9469.Foo Foo9468.foo

    let tryGetFoo (foo: Foo9469) : Foo9468 option =
        match foo with
        | Foo9469.Foo foo -> Some foo
        | Foo9469.Bar -> None
