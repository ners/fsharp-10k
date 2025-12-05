namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3429 =
    | Foo of Foo3428
    | Bar

[<RequireQualifiedAccess>]
module Foo3429 =
    let foo: Foo3429 = Foo3429.Foo Foo3428.foo

    let tryGetFoo (foo: Foo3429) : Foo3428 option =
        match foo with
        | Foo3429.Foo foo -> Some foo
        | Foo3429.Bar -> None
