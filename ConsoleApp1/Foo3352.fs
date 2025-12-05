namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3352 =
    | Foo of Foo3351
    | Bar

[<RequireQualifiedAccess>]
module Foo3352 =
    let foo: Foo3352 = Foo3352.Foo Foo3351.foo

    let tryGetFoo (foo: Foo3352) : Foo3351 option =
        match foo with
        | Foo3352.Foo foo -> Some foo
        | Foo3352.Bar -> None
