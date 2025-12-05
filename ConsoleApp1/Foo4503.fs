namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4503 =
    | Foo of Foo4502
    | Bar

[<RequireQualifiedAccess>]
module Foo4503 =
    let foo: Foo4503 = Foo4503.Foo Foo4502.foo

    let tryGetFoo (foo: Foo4503) : Foo4502 option =
        match foo with
        | Foo4503.Foo foo -> Some foo
        | Foo4503.Bar -> None
