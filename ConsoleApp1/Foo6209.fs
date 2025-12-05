namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6209 =
    | Foo of Foo6208
    | Bar

[<RequireQualifiedAccess>]
module Foo6209 =
    let foo: Foo6209 = Foo6209.Foo Foo6208.foo

    let tryGetFoo (foo: Foo6209) : Foo6208 option =
        match foo with
        | Foo6209.Foo foo -> Some foo
        | Foo6209.Bar -> None
