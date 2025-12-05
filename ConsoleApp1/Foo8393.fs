namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8393 =
    | Foo of Foo8392
    | Bar

[<RequireQualifiedAccess>]
module Foo8393 =
    let foo: Foo8393 = Foo8393.Foo Foo8392.foo

    let tryGetFoo (foo: Foo8393) : Foo8392 option =
        match foo with
        | Foo8393.Foo foo -> Some foo
        | Foo8393.Bar -> None
