namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo712 =
    | Foo of Foo711
    | Bar

[<RequireQualifiedAccess>]
module Foo712 =
    let foo: Foo712 = Foo712.Foo Foo711.foo

    let tryGetFoo (foo: Foo712) : Foo711 option =
        match foo with
        | Foo712.Foo foo -> Some foo
        | Foo712.Bar -> None
