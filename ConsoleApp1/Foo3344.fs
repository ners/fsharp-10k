namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3344 =
    | Foo of Foo3343
    | Bar

[<RequireQualifiedAccess>]
module Foo3344 =
    let foo: Foo3344 = Foo3344.Foo Foo3343.foo

    let tryGetFoo (foo: Foo3344) : Foo3343 option =
        match foo with
        | Foo3344.Foo foo -> Some foo
        | Foo3344.Bar -> None
