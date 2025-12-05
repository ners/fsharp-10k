namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6361 =
    | Foo of Foo6360
    | Bar

[<RequireQualifiedAccess>]
module Foo6361 =
    let foo: Foo6361 = Foo6361.Foo Foo6360.foo

    let tryGetFoo (foo: Foo6361) : Foo6360 option =
        match foo with
        | Foo6361.Foo foo -> Some foo
        | Foo6361.Bar -> None
