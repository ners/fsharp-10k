namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6107 =
    | Foo of Foo6106
    | Bar

[<RequireQualifiedAccess>]
module Foo6107 =
    let foo: Foo6107 = Foo6107.Foo Foo6106.foo

    let tryGetFoo (foo: Foo6107) : Foo6106 option =
        match foo with
        | Foo6107.Foo foo -> Some foo
        | Foo6107.Bar -> None
