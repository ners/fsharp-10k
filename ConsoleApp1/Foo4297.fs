namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4297 =
    | Foo of Foo4296
    | Bar

[<RequireQualifiedAccess>]
module Foo4297 =
    let foo: Foo4297 = Foo4297.Foo Foo4296.foo

    let tryGetFoo (foo: Foo4297) : Foo4296 option =
        match foo with
        | Foo4297.Foo foo -> Some foo
        | Foo4297.Bar -> None
