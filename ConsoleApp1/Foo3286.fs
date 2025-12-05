namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3286 =
    | Foo of Foo3285
    | Bar

[<RequireQualifiedAccess>]
module Foo3286 =
    let foo: Foo3286 = Foo3286.Foo Foo3285.foo

    let tryGetFoo (foo: Foo3286) : Foo3285 option =
        match foo with
        | Foo3286.Foo foo -> Some foo
        | Foo3286.Bar -> None
