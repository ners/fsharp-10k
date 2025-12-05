namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6736 =
    | Foo of Foo6735
    | Bar

[<RequireQualifiedAccess>]
module Foo6736 =
    let foo: Foo6736 = Foo6736.Foo Foo6735.foo

    let tryGetFoo (foo: Foo6736) : Foo6735 option =
        match foo with
        | Foo6736.Foo foo -> Some foo
        | Foo6736.Bar -> None
