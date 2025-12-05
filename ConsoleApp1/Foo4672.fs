namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4672 =
    | Foo of Foo4671
    | Bar

[<RequireQualifiedAccess>]
module Foo4672 =
    let foo: Foo4672 = Foo4672.Foo Foo4671.foo

    let tryGetFoo (foo: Foo4672) : Foo4671 option =
        match foo with
        | Foo4672.Foo foo -> Some foo
        | Foo4672.Bar -> None
