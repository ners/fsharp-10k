namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6218 =
    | Foo of Foo6217
    | Bar

[<RequireQualifiedAccess>]
module Foo6218 =
    let foo: Foo6218 = Foo6218.Foo Foo6217.foo

    let tryGetFoo (foo: Foo6218) : Foo6217 option =
        match foo with
        | Foo6218.Foo foo -> Some foo
        | Foo6218.Bar -> None
