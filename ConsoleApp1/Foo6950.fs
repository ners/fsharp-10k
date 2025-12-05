namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6950 =
    | Foo of Foo6949
    | Bar

[<RequireQualifiedAccess>]
module Foo6950 =
    let foo: Foo6950 = Foo6950.Foo Foo6949.foo

    let tryGetFoo (foo: Foo6950) : Foo6949 option =
        match foo with
        | Foo6950.Foo foo -> Some foo
        | Foo6950.Bar -> None
