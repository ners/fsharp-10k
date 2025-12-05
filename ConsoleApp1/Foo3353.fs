namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3353 =
    | Foo of Foo3352
    | Bar

[<RequireQualifiedAccess>]
module Foo3353 =
    let foo: Foo3353 = Foo3353.Foo Foo3352.foo

    let tryGetFoo (foo: Foo3353) : Foo3352 option =
        match foo with
        | Foo3353.Foo foo -> Some foo
        | Foo3353.Bar -> None
