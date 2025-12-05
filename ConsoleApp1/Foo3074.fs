namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3074 =
    | Foo of Foo3073
    | Bar

[<RequireQualifiedAccess>]
module Foo3074 =
    let foo: Foo3074 = Foo3074.Foo Foo3073.foo

    let tryGetFoo (foo: Foo3074) : Foo3073 option =
        match foo with
        | Foo3074.Foo foo -> Some foo
        | Foo3074.Bar -> None
