namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4329 =
    | Foo of Foo4328
    | Bar

[<RequireQualifiedAccess>]
module Foo4329 =
    let foo: Foo4329 = Foo4329.Foo Foo4328.foo

    let tryGetFoo (foo: Foo4329) : Foo4328 option =
        match foo with
        | Foo4329.Foo foo -> Some foo
        | Foo4329.Bar -> None
