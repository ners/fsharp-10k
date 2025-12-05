namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6210 =
    | Foo of Foo6209
    | Bar

[<RequireQualifiedAccess>]
module Foo6210 =
    let foo: Foo6210 = Foo6210.Foo Foo6209.foo

    let tryGetFoo (foo: Foo6210) : Foo6209 option =
        match foo with
        | Foo6210.Foo foo -> Some foo
        | Foo6210.Bar -> None
