namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3394 =
    | Foo of Foo3393
    | Bar

[<RequireQualifiedAccess>]
module Foo3394 =
    let foo: Foo3394 = Foo3394.Foo Foo3393.foo

    let tryGetFoo (foo: Foo3394) : Foo3393 option =
        match foo with
        | Foo3394.Foo foo -> Some foo
        | Foo3394.Bar -> None
