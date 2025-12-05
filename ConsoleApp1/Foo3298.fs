namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3298 =
    | Foo of Foo3297
    | Bar

[<RequireQualifiedAccess>]
module Foo3298 =
    let foo: Foo3298 = Foo3298.Foo Foo3297.foo

    let tryGetFoo (foo: Foo3298) : Foo3297 option =
        match foo with
        | Foo3298.Foo foo -> Some foo
        | Foo3298.Bar -> None
