namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3218 =
    | Foo of Foo3217
    | Bar

[<RequireQualifiedAccess>]
module Foo3218 =
    let foo: Foo3218 = Foo3218.Foo Foo3217.foo

    let tryGetFoo (foo: Foo3218) : Foo3217 option =
        match foo with
        | Foo3218.Foo foo -> Some foo
        | Foo3218.Bar -> None
