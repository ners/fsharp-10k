namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3521 =
    | Foo of Foo3520
    | Bar

[<RequireQualifiedAccess>]
module Foo3521 =
    let foo: Foo3521 = Foo3521.Foo Foo3520.foo

    let tryGetFoo (foo: Foo3521) : Foo3520 option =
        match foo with
        | Foo3521.Foo foo -> Some foo
        | Foo3521.Bar -> None
