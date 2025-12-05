namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3483 =
    | Foo of Foo3482
    | Bar

[<RequireQualifiedAccess>]
module Foo3483 =
    let foo: Foo3483 = Foo3483.Foo Foo3482.foo

    let tryGetFoo (foo: Foo3483) : Foo3482 option =
        match foo with
        | Foo3483.Foo foo -> Some foo
        | Foo3483.Bar -> None
