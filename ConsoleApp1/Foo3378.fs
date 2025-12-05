namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3378 =
    | Foo of Foo3377
    | Bar

[<RequireQualifiedAccess>]
module Foo3378 =
    let foo: Foo3378 = Foo3378.Foo Foo3377.foo

    let tryGetFoo (foo: Foo3378) : Foo3377 option =
        match foo with
        | Foo3378.Foo foo -> Some foo
        | Foo3378.Bar -> None
