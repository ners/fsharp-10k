namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3118 =
    | Foo of Foo3117
    | Bar

[<RequireQualifiedAccess>]
module Foo3118 =
    let foo: Foo3118 = Foo3118.Foo Foo3117.foo

    let tryGetFoo (foo: Foo3118) : Foo3117 option =
        match foo with
        | Foo3118.Foo foo -> Some foo
        | Foo3118.Bar -> None
