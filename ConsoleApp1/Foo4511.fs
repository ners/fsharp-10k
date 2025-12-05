namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4511 =
    | Foo of Foo4510
    | Bar

[<RequireQualifiedAccess>]
module Foo4511 =
    let foo: Foo4511 = Foo4511.Foo Foo4510.foo

    let tryGetFoo (foo: Foo4511) : Foo4510 option =
        match foo with
        | Foo4511.Foo foo -> Some foo
        | Foo4511.Bar -> None
