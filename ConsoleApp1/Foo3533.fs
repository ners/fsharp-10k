namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3533 =
    | Foo of Foo3532
    | Bar

[<RequireQualifiedAccess>]
module Foo3533 =
    let foo: Foo3533 = Foo3533.Foo Foo3532.foo

    let tryGetFoo (foo: Foo3533) : Foo3532 option =
        match foo with
        | Foo3533.Foo foo -> Some foo
        | Foo3533.Bar -> None
