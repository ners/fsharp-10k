namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4921 =
    | Foo of Foo4920
    | Bar

[<RequireQualifiedAccess>]
module Foo4921 =
    let foo: Foo4921 = Foo4921.Foo Foo4920.foo

    let tryGetFoo (foo: Foo4921) : Foo4920 option =
        match foo with
        | Foo4921.Foo foo -> Some foo
        | Foo4921.Bar -> None
