namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3850 =
    | Foo of Foo3849
    | Bar

[<RequireQualifiedAccess>]
module Foo3850 =
    let foo: Foo3850 = Foo3850.Foo Foo3849.foo

    let tryGetFoo (foo: Foo3850) : Foo3849 option =
        match foo with
        | Foo3850.Foo foo -> Some foo
        | Foo3850.Bar -> None
