namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5361 =
    | Foo of Foo5360
    | Bar

[<RequireQualifiedAccess>]
module Foo5361 =
    let foo: Foo5361 = Foo5361.Foo Foo5360.foo

    let tryGetFoo (foo: Foo5361) : Foo5360 option =
        match foo with
        | Foo5361.Foo foo -> Some foo
        | Foo5361.Bar -> None
