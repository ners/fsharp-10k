namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3434 =
    | Foo of Foo3433
    | Bar

[<RequireQualifiedAccess>]
module Foo3434 =
    let foo: Foo3434 = Foo3434.Foo Foo3433.foo

    let tryGetFoo (foo: Foo3434) : Foo3433 option =
        match foo with
        | Foo3434.Foo foo -> Some foo
        | Foo3434.Bar -> None
