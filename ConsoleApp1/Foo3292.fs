namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3292 =
    | Foo of Foo3291
    | Bar

[<RequireQualifiedAccess>]
module Foo3292 =
    let foo: Foo3292 = Foo3292.Foo Foo3291.foo

    let tryGetFoo (foo: Foo3292) : Foo3291 option =
        match foo with
        | Foo3292.Foo foo -> Some foo
        | Foo3292.Bar -> None
