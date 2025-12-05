namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6031 =
    | Foo of Foo6030
    | Bar

[<RequireQualifiedAccess>]
module Foo6031 =
    let foo: Foo6031 = Foo6031.Foo Foo6030.foo

    let tryGetFoo (foo: Foo6031) : Foo6030 option =
        match foo with
        | Foo6031.Foo foo -> Some foo
        | Foo6031.Bar -> None
