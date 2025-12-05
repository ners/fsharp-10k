namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4071 =
    | Foo of Foo4070
    | Bar

[<RequireQualifiedAccess>]
module Foo4071 =
    let foo: Foo4071 = Foo4071.Foo Foo4070.foo

    let tryGetFoo (foo: Foo4071) : Foo4070 option =
        match foo with
        | Foo4071.Foo foo -> Some foo
        | Foo4071.Bar -> None
