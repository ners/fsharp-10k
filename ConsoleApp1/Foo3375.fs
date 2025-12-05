namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3375 =
    | Foo of Foo3374
    | Bar

[<RequireQualifiedAccess>]
module Foo3375 =
    let foo: Foo3375 = Foo3375.Foo Foo3374.foo

    let tryGetFoo (foo: Foo3375) : Foo3374 option =
        match foo with
        | Foo3375.Foo foo -> Some foo
        | Foo3375.Bar -> None
