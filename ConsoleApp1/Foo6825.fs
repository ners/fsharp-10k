namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6825 =
    | Foo of Foo6824
    | Bar

[<RequireQualifiedAccess>]
module Foo6825 =
    let foo: Foo6825 = Foo6825.Foo Foo6824.foo

    let tryGetFoo (foo: Foo6825) : Foo6824 option =
        match foo with
        | Foo6825.Foo foo -> Some foo
        | Foo6825.Bar -> None
