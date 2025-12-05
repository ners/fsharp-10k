namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4341 =
    | Foo of Foo4340
    | Bar

[<RequireQualifiedAccess>]
module Foo4341 =
    let foo: Foo4341 = Foo4341.Foo Foo4340.foo

    let tryGetFoo (foo: Foo4341) : Foo4340 option =
        match foo with
        | Foo4341.Foo foo -> Some foo
        | Foo4341.Bar -> None
