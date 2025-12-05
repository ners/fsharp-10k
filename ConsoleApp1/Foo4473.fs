namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4473 =
    | Foo of Foo4472
    | Bar

[<RequireQualifiedAccess>]
module Foo4473 =
    let foo: Foo4473 = Foo4473.Foo Foo4472.foo

    let tryGetFoo (foo: Foo4473) : Foo4472 option =
        match foo with
        | Foo4473.Foo foo -> Some foo
        | Foo4473.Bar -> None
