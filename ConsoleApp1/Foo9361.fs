namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9361 =
    | Foo of Foo9360
    | Bar

[<RequireQualifiedAccess>]
module Foo9361 =
    let foo: Foo9361 = Foo9361.Foo Foo9360.foo

    let tryGetFoo (foo: Foo9361) : Foo9360 option =
        match foo with
        | Foo9361.Foo foo -> Some foo
        | Foo9361.Bar -> None
