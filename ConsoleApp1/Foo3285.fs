namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3285 =
    | Foo of Foo3284
    | Bar

[<RequireQualifiedAccess>]
module Foo3285 =
    let foo: Foo3285 = Foo3285.Foo Foo3284.foo

    let tryGetFoo (foo: Foo3285) : Foo3284 option =
        match foo with
        | Foo3285.Foo foo -> Some foo
        | Foo3285.Bar -> None
