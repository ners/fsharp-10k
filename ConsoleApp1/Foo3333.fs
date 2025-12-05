namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3333 =
    | Foo of Foo3332
    | Bar

[<RequireQualifiedAccess>]
module Foo3333 =
    let foo: Foo3333 = Foo3333.Foo Foo3332.foo

    let tryGetFoo (foo: Foo3333) : Foo3332 option =
        match foo with
        | Foo3333.Foo foo -> Some foo
        | Foo3333.Bar -> None
