namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3231 =
    | Foo of Foo3230
    | Bar

[<RequireQualifiedAccess>]
module Foo3231 =
    let foo: Foo3231 = Foo3231.Foo Foo3230.foo

    let tryGetFoo (foo: Foo3231) : Foo3230 option =
        match foo with
        | Foo3231.Foo foo -> Some foo
        | Foo3231.Bar -> None
