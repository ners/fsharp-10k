namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3395 =
    | Foo of Foo3394
    | Bar

[<RequireQualifiedAccess>]
module Foo3395 =
    let foo: Foo3395 = Foo3395.Foo Foo3394.foo

    let tryGetFoo (foo: Foo3395) : Foo3394 option =
        match foo with
        | Foo3395.Foo foo -> Some foo
        | Foo3395.Bar -> None
