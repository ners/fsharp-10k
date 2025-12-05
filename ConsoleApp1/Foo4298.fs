namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4298 =
    | Foo of Foo4297
    | Bar

[<RequireQualifiedAccess>]
module Foo4298 =
    let foo: Foo4298 = Foo4298.Foo Foo4297.foo

    let tryGetFoo (foo: Foo4298) : Foo4297 option =
        match foo with
        | Foo4298.Foo foo -> Some foo
        | Foo4298.Bar -> None
