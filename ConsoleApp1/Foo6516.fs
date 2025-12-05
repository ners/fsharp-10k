namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6516 =
    | Foo of Foo6515
    | Bar

[<RequireQualifiedAccess>]
module Foo6516 =
    let foo: Foo6516 = Foo6516.Foo Foo6515.foo

    let tryGetFoo (foo: Foo6516) : Foo6515 option =
        match foo with
        | Foo6516.Foo foo -> Some foo
        | Foo6516.Bar -> None
