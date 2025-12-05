namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4328 =
    | Foo of Foo4327
    | Bar

[<RequireQualifiedAccess>]
module Foo4328 =
    let foo: Foo4328 = Foo4328.Foo Foo4327.foo

    let tryGetFoo (foo: Foo4328) : Foo4327 option =
        match foo with
        | Foo4328.Foo foo -> Some foo
        | Foo4328.Bar -> None
