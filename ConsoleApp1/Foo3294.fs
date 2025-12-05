namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3294 =
    | Foo of Foo3293
    | Bar

[<RequireQualifiedAccess>]
module Foo3294 =
    let foo: Foo3294 = Foo3294.Foo Foo3293.foo

    let tryGetFoo (foo: Foo3294) : Foo3293 option =
        match foo with
        | Foo3294.Foo foo -> Some foo
        | Foo3294.Bar -> None
