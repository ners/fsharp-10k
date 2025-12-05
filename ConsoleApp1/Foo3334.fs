namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3334 =
    | Foo of Foo3333
    | Bar

[<RequireQualifiedAccess>]
module Foo3334 =
    let foo: Foo3334 = Foo3334.Foo Foo3333.foo

    let tryGetFoo (foo: Foo3334) : Foo3333 option =
        match foo with
        | Foo3334.Foo foo -> Some foo
        | Foo3334.Bar -> None
