namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3200 =
    | Foo of Foo3199
    | Bar

[<RequireQualifiedAccess>]
module Foo3200 =
    let foo: Foo3200 = Foo3200.Foo Foo3199.foo

    let tryGetFoo (foo: Foo3200) : Foo3199 option =
        match foo with
        | Foo3200.Foo foo -> Some foo
        | Foo3200.Bar -> None
