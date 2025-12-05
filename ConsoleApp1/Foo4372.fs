namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4372 =
    | Foo of Foo4371
    | Bar

[<RequireQualifiedAccess>]
module Foo4372 =
    let foo: Foo4372 = Foo4372.Foo Foo4371.foo

    let tryGetFoo (foo: Foo4372) : Foo4371 option =
        match foo with
        | Foo4372.Foo foo -> Some foo
        | Foo4372.Bar -> None
