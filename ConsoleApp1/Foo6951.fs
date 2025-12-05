namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6951 =
    | Foo of Foo6950
    | Bar

[<RequireQualifiedAccess>]
module Foo6951 =
    let foo: Foo6951 = Foo6951.Foo Foo6950.foo

    let tryGetFoo (foo: Foo6951) : Foo6950 option =
        match foo with
        | Foo6951.Foo foo -> Some foo
        | Foo6951.Bar -> None
