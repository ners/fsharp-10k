namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6193 =
    | Foo of Foo6192
    | Bar

[<RequireQualifiedAccess>]
module Foo6193 =
    let foo: Foo6193 = Foo6193.Foo Foo6192.foo

    let tryGetFoo (foo: Foo6193) : Foo6192 option =
        match foo with
        | Foo6193.Foo foo -> Some foo
        | Foo6193.Bar -> None
