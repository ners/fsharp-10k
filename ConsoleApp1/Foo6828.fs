namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6828 =
    | Foo of Foo6827
    | Bar

[<RequireQualifiedAccess>]
module Foo6828 =
    let foo: Foo6828 = Foo6828.Foo Foo6827.foo

    let tryGetFoo (foo: Foo6828) : Foo6827 option =
        match foo with
        | Foo6828.Foo foo -> Some foo
        | Foo6828.Bar -> None
