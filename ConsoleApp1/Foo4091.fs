namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4091 =
    | Foo of Foo4090
    | Bar

[<RequireQualifiedAccess>]
module Foo4091 =
    let foo: Foo4091 = Foo4091.Foo Foo4090.foo

    let tryGetFoo (foo: Foo4091) : Foo4090 option =
        match foo with
        | Foo4091.Foo foo -> Some foo
        | Foo4091.Bar -> None
