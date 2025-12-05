namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo361 =
    | Foo of Foo360
    | Bar

[<RequireQualifiedAccess>]
module Foo361 =
    let foo: Foo361 = Foo361.Foo Foo360.foo

    let tryGetFoo (foo: Foo361) : Foo360 option =
        match foo with
        | Foo361.Foo foo -> Some foo
        | Foo361.Bar -> None
