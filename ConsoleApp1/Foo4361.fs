namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4361 =
    | Foo of Foo4360
    | Bar

[<RequireQualifiedAccess>]
module Foo4361 =
    let foo: Foo4361 = Foo4361.Foo Foo4360.foo

    let tryGetFoo (foo: Foo4361) : Foo4360 option =
        match foo with
        | Foo4361.Foo foo -> Some foo
        | Foo4361.Bar -> None
