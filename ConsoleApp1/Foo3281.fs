namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3281 =
    | Foo of Foo3280
    | Bar

[<RequireQualifiedAccess>]
module Foo3281 =
    let foo: Foo3281 = Foo3281.Foo Foo3280.foo

    let tryGetFoo (foo: Foo3281) : Foo3280 option =
        match foo with
        | Foo3281.Foo foo -> Some foo
        | Foo3281.Bar -> None
