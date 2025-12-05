namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo502 =
    | Foo of Foo501
    | Bar

[<RequireQualifiedAccess>]
module Foo502 =
    let foo: Foo502 = Foo502.Foo Foo501.foo

    let tryGetFoo (foo: Foo502) : Foo501 option =
        match foo with
        | Foo502.Foo foo -> Some foo
        | Foo502.Bar -> None
