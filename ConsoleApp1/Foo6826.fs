namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6826 =
    | Foo of Foo6825
    | Bar

[<RequireQualifiedAccess>]
module Foo6826 =
    let foo: Foo6826 = Foo6826.Foo Foo6825.foo

    let tryGetFoo (foo: Foo6826) : Foo6825 option =
        match foo with
        | Foo6826.Foo foo -> Some foo
        | Foo6826.Bar -> None
