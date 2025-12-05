namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4685 =
    | Foo of Foo4684
    | Bar

[<RequireQualifiedAccess>]
module Foo4685 =
    let foo: Foo4685 = Foo4685.Foo Foo4684.foo

    let tryGetFoo (foo: Foo4685) : Foo4684 option =
        match foo with
        | Foo4685.Foo foo -> Some foo
        | Foo4685.Bar -> None
