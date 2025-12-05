namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6075 =
    | Foo of Foo6074
    | Bar

[<RequireQualifiedAccess>]
module Foo6075 =
    let foo: Foo6075 = Foo6075.Foo Foo6074.foo

    let tryGetFoo (foo: Foo6075) : Foo6074 option =
        match foo with
        | Foo6075.Foo foo -> Some foo
        | Foo6075.Bar -> None
