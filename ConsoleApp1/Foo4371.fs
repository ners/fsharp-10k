namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4371 =
    | Foo of Foo4370
    | Bar

[<RequireQualifiedAccess>]
module Foo4371 =
    let foo: Foo4371 = Foo4371.Foo Foo4370.foo

    let tryGetFoo (foo: Foo4371) : Foo4370 option =
        match foo with
        | Foo4371.Foo foo -> Some foo
        | Foo4371.Bar -> None
