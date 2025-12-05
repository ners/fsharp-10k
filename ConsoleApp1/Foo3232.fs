namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3232 =
    | Foo of Foo3231
    | Bar

[<RequireQualifiedAccess>]
module Foo3232 =
    let foo: Foo3232 = Foo3232.Foo Foo3231.foo

    let tryGetFoo (foo: Foo3232) : Foo3231 option =
        match foo with
        | Foo3232.Foo foo -> Some foo
        | Foo3232.Bar -> None
