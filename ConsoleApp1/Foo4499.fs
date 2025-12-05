namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4499 =
    | Foo of Foo4498
    | Bar

[<RequireQualifiedAccess>]
module Foo4499 =
    let foo: Foo4499 = Foo4499.Foo Foo4498.foo

    let tryGetFoo (foo: Foo4499) : Foo4498 option =
        match foo with
        | Foo4499.Foo foo -> Some foo
        | Foo4499.Bar -> None
