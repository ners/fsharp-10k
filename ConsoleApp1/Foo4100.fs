namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4100 =
    | Foo of Foo4099
    | Bar

[<RequireQualifiedAccess>]
module Foo4100 =
    let foo: Foo4100 = Foo4100.Foo Foo4099.foo

    let tryGetFoo (foo: Foo4100) : Foo4099 option =
        match foo with
        | Foo4100.Foo foo -> Some foo
        | Foo4100.Bar -> None
