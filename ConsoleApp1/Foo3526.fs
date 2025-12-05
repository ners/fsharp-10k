namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3526 =
    | Foo of Foo3525
    | Bar

[<RequireQualifiedAccess>]
module Foo3526 =
    let foo: Foo3526 = Foo3526.Foo Foo3525.foo

    let tryGetFoo (foo: Foo3526) : Foo3525 option =
        match foo with
        | Foo3526.Foo foo -> Some foo
        | Foo3526.Bar -> None
