namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3409 =
    | Foo of Foo3408
    | Bar

[<RequireQualifiedAccess>]
module Foo3409 =
    let foo: Foo3409 = Foo3409.Foo Foo3408.foo

    let tryGetFoo (foo: Foo3409) : Foo3408 option =
        match foo with
        | Foo3409.Foo foo -> Some foo
        | Foo3409.Bar -> None
