namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3212 =
    | Foo of Foo3211
    | Bar

[<RequireQualifiedAccess>]
module Foo3212 =
    let foo: Foo3212 = Foo3212.Foo Foo3211.foo

    let tryGetFoo (foo: Foo3212) : Foo3211 option =
        match foo with
        | Foo3212.Foo foo -> Some foo
        | Foo3212.Bar -> None
