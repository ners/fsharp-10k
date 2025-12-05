namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3137 =
    | Foo of Foo3136
    | Bar

[<RequireQualifiedAccess>]
module Foo3137 =
    let foo: Foo3137 = Foo3137.Foo Foo3136.foo

    let tryGetFoo (foo: Foo3137) : Foo3136 option =
        match foo with
        | Foo3137.Foo foo -> Some foo
        | Foo3137.Bar -> None
