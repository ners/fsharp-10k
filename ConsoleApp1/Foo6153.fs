namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6153 =
    | Foo of Foo6152
    | Bar

[<RequireQualifiedAccess>]
module Foo6153 =
    let foo: Foo6153 = Foo6153.Foo Foo6152.foo

    let tryGetFoo (foo: Foo6153) : Foo6152 option =
        match foo with
        | Foo6153.Foo foo -> Some foo
        | Foo6153.Bar -> None
