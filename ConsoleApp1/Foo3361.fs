namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3361 =
    | Foo of Foo3360
    | Bar

[<RequireQualifiedAccess>]
module Foo3361 =
    let foo: Foo3361 = Foo3361.Foo Foo3360.foo

    let tryGetFoo (foo: Foo3361) : Foo3360 option =
        match foo with
        | Foo3361.Foo foo -> Some foo
        | Foo3361.Bar -> None
