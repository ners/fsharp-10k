namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3383 =
    | Foo of Foo3382
    | Bar

[<RequireQualifiedAccess>]
module Foo3383 =
    let foo: Foo3383 = Foo3383.Foo Foo3382.foo

    let tryGetFoo (foo: Foo3383) : Foo3382 option =
        match foo with
        | Foo3383.Foo foo -> Some foo
        | Foo3383.Bar -> None
