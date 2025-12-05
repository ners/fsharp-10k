namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3045 =
    | Foo of Foo3044
    | Bar

[<RequireQualifiedAccess>]
module Foo3045 =
    let foo: Foo3045 = Foo3045.Foo Foo3044.foo

    let tryGetFoo (foo: Foo3045) : Foo3044 option =
        match foo with
        | Foo3045.Foo foo -> Some foo
        | Foo3045.Bar -> None
