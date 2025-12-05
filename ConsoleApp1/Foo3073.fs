namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3073 =
    | Foo of Foo3072
    | Bar

[<RequireQualifiedAccess>]
module Foo3073 =
    let foo: Foo3073 = Foo3073.Foo Foo3072.foo

    let tryGetFoo (foo: Foo3073) : Foo3072 option =
        match foo with
        | Foo3073.Foo foo -> Some foo
        | Foo3073.Bar -> None
