namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6829 =
    | Foo of Foo6828
    | Bar

[<RequireQualifiedAccess>]
module Foo6829 =
    let foo: Foo6829 = Foo6829.Foo Foo6828.foo

    let tryGetFoo (foo: Foo6829) : Foo6828 option =
        match foo with
        | Foo6829.Foo foo -> Some foo
        | Foo6829.Bar -> None
