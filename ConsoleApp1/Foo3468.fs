namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3468 =
    | Foo of Foo3467
    | Bar

[<RequireQualifiedAccess>]
module Foo3468 =
    let foo: Foo3468 = Foo3468.Foo Foo3467.foo

    let tryGetFoo (foo: Foo3468) : Foo3467 option =
        match foo with
        | Foo3468.Foo foo -> Some foo
        | Foo3468.Bar -> None
