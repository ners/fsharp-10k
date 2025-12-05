namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3052 =
    | Foo of Foo3051
    | Bar

[<RequireQualifiedAccess>]
module Foo3052 =
    let foo: Foo3052 = Foo3052.Foo Foo3051.foo

    let tryGetFoo (foo: Foo3052) : Foo3051 option =
        match foo with
        | Foo3052.Foo foo -> Some foo
        | Foo3052.Bar -> None
