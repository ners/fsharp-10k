namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3299 =
    | Foo of Foo3298
    | Bar

[<RequireQualifiedAccess>]
module Foo3299 =
    let foo: Foo3299 = Foo3299.Foo Foo3298.foo

    let tryGetFoo (foo: Foo3299) : Foo3298 option =
        match foo with
        | Foo3299.Foo foo -> Some foo
        | Foo3299.Bar -> None
