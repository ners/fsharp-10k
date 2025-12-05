namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3351 =
    | Foo of Foo3350
    | Bar

[<RequireQualifiedAccess>]
module Foo3351 =
    let foo: Foo3351 = Foo3351.Foo Foo3350.foo

    let tryGetFoo (foo: Foo3351) : Foo3350 option =
        match foo with
        | Foo3351.Foo foo -> Some foo
        | Foo3351.Bar -> None
