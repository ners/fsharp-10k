namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3416 =
    | Foo of Foo3415
    | Bar

[<RequireQualifiedAccess>]
module Foo3416 =
    let foo: Foo3416 = Foo3416.Foo Foo3415.foo

    let tryGetFoo (foo: Foo3416) : Foo3415 option =
        match foo with
        | Foo3416.Foo foo -> Some foo
        | Foo3416.Bar -> None
