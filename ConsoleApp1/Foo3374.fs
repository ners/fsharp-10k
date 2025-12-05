namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3374 =
    | Foo of Foo3373
    | Bar

[<RequireQualifiedAccess>]
module Foo3374 =
    let foo: Foo3374 = Foo3374.Foo Foo3373.foo

    let tryGetFoo (foo: Foo3374) : Foo3373 option =
        match foo with
        | Foo3374.Foo foo -> Some foo
        | Foo3374.Bar -> None
