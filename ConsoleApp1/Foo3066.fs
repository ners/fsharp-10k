namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3066 =
    | Foo of Foo3065
    | Bar

[<RequireQualifiedAccess>]
module Foo3066 =
    let foo: Foo3066 = Foo3066.Foo Foo3065.foo

    let tryGetFoo (foo: Foo3066) : Foo3065 option =
        match foo with
        | Foo3066.Foo foo -> Some foo
        | Foo3066.Bar -> None
