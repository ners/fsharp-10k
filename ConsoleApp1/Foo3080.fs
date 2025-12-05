namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3080 =
    | Foo of Foo3079
    | Bar

[<RequireQualifiedAccess>]
module Foo3080 =
    let foo: Foo3080 = Foo3080.Foo Foo3079.foo

    let tryGetFoo (foo: Foo3080) : Foo3079 option =
        match foo with
        | Foo3080.Foo foo -> Some foo
        | Foo3080.Bar -> None
