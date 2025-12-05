namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3055 =
    | Foo of Foo3054
    | Bar

[<RequireQualifiedAccess>]
module Foo3055 =
    let foo: Foo3055 = Foo3055.Foo Foo3054.foo

    let tryGetFoo (foo: Foo3055) : Foo3054 option =
        match foo with
        | Foo3055.Foo foo -> Some foo
        | Foo3055.Bar -> None
