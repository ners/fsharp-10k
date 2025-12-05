namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3193 =
    | Foo of Foo3192
    | Bar

[<RequireQualifiedAccess>]
module Foo3193 =
    let foo: Foo3193 = Foo3193.Foo Foo3192.foo

    let tryGetFoo (foo: Foo3193) : Foo3192 option =
        match foo with
        | Foo3193.Foo foo -> Some foo
        | Foo3193.Bar -> None
