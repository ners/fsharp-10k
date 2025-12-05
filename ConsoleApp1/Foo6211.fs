namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6211 =
    | Foo of Foo6210
    | Bar

[<RequireQualifiedAccess>]
module Foo6211 =
    let foo: Foo6211 = Foo6211.Foo Foo6210.foo

    let tryGetFoo (foo: Foo6211) : Foo6210 option =
        match foo with
        | Foo6211.Foo foo -> Some foo
        | Foo6211.Bar -> None
