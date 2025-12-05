namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6376 =
    | Foo of Foo6375
    | Bar

[<RequireQualifiedAccess>]
module Foo6376 =
    let foo: Foo6376 = Foo6376.Foo Foo6375.foo

    let tryGetFoo (foo: Foo6376) : Foo6375 option =
        match foo with
        | Foo6376.Foo foo -> Some foo
        | Foo6376.Bar -> None
