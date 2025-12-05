namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo266 =
    | Foo of Foo265
    | Bar

[<RequireQualifiedAccess>]
module Foo266 =
    let foo: Foo266 = Foo266.Foo Foo265.foo

    let tryGetFoo (foo: Foo266) : Foo265 option =
        match foo with
        | Foo266.Foo foo -> Some foo
        | Foo266.Bar -> None
