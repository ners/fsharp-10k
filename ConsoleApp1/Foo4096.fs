namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4096 =
    | Foo of Foo4095
    | Bar

[<RequireQualifiedAccess>]
module Foo4096 =
    let foo: Foo4096 = Foo4096.Foo Foo4095.foo

    let tryGetFoo (foo: Foo4096) : Foo4095 option =
        match foo with
        | Foo4096.Foo foo -> Some foo
        | Foo4096.Bar -> None
