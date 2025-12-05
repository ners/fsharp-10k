namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3091 =
    | Foo of Foo3090
    | Bar

[<RequireQualifiedAccess>]
module Foo3091 =
    let foo: Foo3091 = Foo3091.Foo Foo3090.foo

    let tryGetFoo (foo: Foo3091) : Foo3090 option =
        match foo with
        | Foo3091.Foo foo -> Some foo
        | Foo3091.Bar -> None
