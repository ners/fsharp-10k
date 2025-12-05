namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6120 =
    | Foo of Foo6119
    | Bar

[<RequireQualifiedAccess>]
module Foo6120 =
    let foo: Foo6120 = Foo6120.Foo Foo6119.foo

    let tryGetFoo (foo: Foo6120) : Foo6119 option =
        match foo with
        | Foo6120.Foo foo -> Some foo
        | Foo6120.Bar -> None
