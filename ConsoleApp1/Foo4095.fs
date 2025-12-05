namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4095 =
    | Foo of Foo4094
    | Bar

[<RequireQualifiedAccess>]
module Foo4095 =
    let foo: Foo4095 = Foo4095.Foo Foo4094.foo

    let tryGetFoo (foo: Foo4095) : Foo4094 option =
        match foo with
        | Foo4095.Foo foo -> Some foo
        | Foo4095.Bar -> None
