namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4111 =
    | Foo of Foo4110
    | Bar

[<RequireQualifiedAccess>]
module Foo4111 =
    let foo: Foo4111 = Foo4111.Foo Foo4110.foo

    let tryGetFoo (foo: Foo4111) : Foo4110 option =
        match foo with
        | Foo4111.Foo foo -> Some foo
        | Foo4111.Bar -> None
