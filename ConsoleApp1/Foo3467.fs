namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3467 =
    | Foo of Foo3466
    | Bar

[<RequireQualifiedAccess>]
module Foo3467 =
    let foo: Foo3467 = Foo3467.Foo Foo3466.foo

    let tryGetFoo (foo: Foo3467) : Foo3466 option =
        match foo with
        | Foo3467.Foo foo -> Some foo
        | Foo3467.Bar -> None
