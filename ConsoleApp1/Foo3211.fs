namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3211 =
    | Foo of Foo3210
    | Bar

[<RequireQualifiedAccess>]
module Foo3211 =
    let foo: Foo3211 = Foo3211.Foo Foo3210.foo

    let tryGetFoo (foo: Foo3211) : Foo3210 option =
        match foo with
        | Foo3211.Foo foo -> Some foo
        | Foo3211.Bar -> None
