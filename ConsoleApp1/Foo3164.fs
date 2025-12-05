namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3164 =
    | Foo of Foo3163
    | Bar

[<RequireQualifiedAccess>]
module Foo3164 =
    let foo: Foo3164 = Foo3164.Foo Foo3163.foo

    let tryGetFoo (foo: Foo3164) : Foo3163 option =
        match foo with
        | Foo3164.Foo foo -> Some foo
        | Foo3164.Bar -> None
