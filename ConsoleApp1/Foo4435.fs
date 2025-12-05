namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4435 =
    | Foo of Foo4434
    | Bar

[<RequireQualifiedAccess>]
module Foo4435 =
    let foo: Foo4435 = Foo4435.Foo Foo4434.foo

    let tryGetFoo (foo: Foo4435) : Foo4434 option =
        match foo with
        | Foo4435.Foo foo -> Some foo
        | Foo4435.Bar -> None
