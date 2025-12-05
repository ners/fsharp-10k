namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4549 =
    | Foo of Foo4548
    | Bar

[<RequireQualifiedAccess>]
module Foo4549 =
    let foo: Foo4549 = Foo4549.Foo Foo4548.foo

    let tryGetFoo (foo: Foo4549) : Foo4548 option =
        match foo with
        | Foo4549.Foo foo -> Some foo
        | Foo4549.Bar -> None
