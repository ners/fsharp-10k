namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo848 =
    | Foo of Foo847
    | Bar

[<RequireQualifiedAccess>]
module Foo848 =
    let foo: Foo848 = Foo848.Foo Foo847.foo

    let tryGetFoo (foo: Foo848) : Foo847 option =
        match foo with
        | Foo848.Foo foo -> Some foo
        | Foo848.Bar -> None
