namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3254 =
    | Foo of Foo3253
    | Bar

[<RequireQualifiedAccess>]
module Foo3254 =
    let foo: Foo3254 = Foo3254.Foo Foo3253.foo

    let tryGetFoo (foo: Foo3254) : Foo3253 option =
        match foo with
        | Foo3254.Foo foo -> Some foo
        | Foo3254.Bar -> None
