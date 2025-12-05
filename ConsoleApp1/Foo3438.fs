namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3438 =
    | Foo of Foo3437
    | Bar

[<RequireQualifiedAccess>]
module Foo3438 =
    let foo: Foo3438 = Foo3438.Foo Foo3437.foo

    let tryGetFoo (foo: Foo3438) : Foo3437 option =
        match foo with
        | Foo3438.Foo foo -> Some foo
        | Foo3438.Bar -> None
