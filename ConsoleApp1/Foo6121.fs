namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6121 =
    | Foo of Foo6120
    | Bar

[<RequireQualifiedAccess>]
module Foo6121 =
    let foo: Foo6121 = Foo6121.Foo Foo6120.foo

    let tryGetFoo (foo: Foo6121) : Foo6120 option =
        match foo with
        | Foo6121.Foo foo -> Some foo
        | Foo6121.Bar -> None
