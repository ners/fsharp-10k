namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3410 =
    | Foo of Foo3409
    | Bar

[<RequireQualifiedAccess>]
module Foo3410 =
    let foo: Foo3410 = Foo3410.Foo Foo3409.foo

    let tryGetFoo (foo: Foo3410) : Foo3409 option =
        match foo with
        | Foo3410.Foo foo -> Some foo
        | Foo3410.Bar -> None
