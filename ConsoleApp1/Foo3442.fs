namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3442 =
    | Foo of Foo3441
    | Bar

[<RequireQualifiedAccess>]
module Foo3442 =
    let foo: Foo3442 = Foo3442.Foo Foo3441.foo

    let tryGetFoo (foo: Foo3442) : Foo3441 option =
        match foo with
        | Foo3442.Foo foo -> Some foo
        | Foo3442.Bar -> None
