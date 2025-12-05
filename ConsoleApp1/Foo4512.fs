namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4512 =
    | Foo of Foo4511
    | Bar

[<RequireQualifiedAccess>]
module Foo4512 =
    let foo: Foo4512 = Foo4512.Foo Foo4511.foo

    let tryGetFoo (foo: Foo4512) : Foo4511 option =
        match foo with
        | Foo4512.Foo foo -> Some foo
        | Foo4512.Bar -> None
