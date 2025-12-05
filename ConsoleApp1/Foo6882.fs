namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6882 =
    | Foo of Foo6881
    | Bar

[<RequireQualifiedAccess>]
module Foo6882 =
    let foo: Foo6882 = Foo6882.Foo Foo6881.foo

    let tryGetFoo (foo: Foo6882) : Foo6881 option =
        match foo with
        | Foo6882.Foo foo -> Some foo
        | Foo6882.Bar -> None
