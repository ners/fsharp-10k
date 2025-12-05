namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6095 =
    | Foo of Foo6094
    | Bar

[<RequireQualifiedAccess>]
module Foo6095 =
    let foo: Foo6095 = Foo6095.Foo Foo6094.foo

    let tryGetFoo (foo: Foo6095) : Foo6094 option =
        match foo with
        | Foo6095.Foo foo -> Some foo
        | Foo6095.Bar -> None
