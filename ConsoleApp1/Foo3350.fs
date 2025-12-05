namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3350 =
    | Foo of Foo3349
    | Bar

[<RequireQualifiedAccess>]
module Foo3350 =
    let foo: Foo3350 = Foo3350.Foo Foo3349.foo

    let tryGetFoo (foo: Foo3350) : Foo3349 option =
        match foo with
        | Foo3350.Foo foo -> Some foo
        | Foo3350.Bar -> None
