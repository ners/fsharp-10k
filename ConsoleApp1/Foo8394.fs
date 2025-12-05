namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8394 =
    | Foo of Foo8393
    | Bar

[<RequireQualifiedAccess>]
module Foo8394 =
    let foo: Foo8394 = Foo8394.Foo Foo8393.foo

    let tryGetFoo (foo: Foo8394) : Foo8393 option =
        match foo with
        | Foo8394.Foo foo -> Some foo
        | Foo8394.Bar -> None
