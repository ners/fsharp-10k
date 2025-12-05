namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4288 =
    | Foo of Foo4287
    | Bar

[<RequireQualifiedAccess>]
module Foo4288 =
    let foo: Foo4288 = Foo4288.Foo Foo4287.foo

    let tryGetFoo (foo: Foo4288) : Foo4287 option =
        match foo with
        | Foo4288.Foo foo -> Some foo
        | Foo4288.Bar -> None
