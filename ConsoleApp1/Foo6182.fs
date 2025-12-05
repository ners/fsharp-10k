namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6182 =
    | Foo of Foo6181
    | Bar

[<RequireQualifiedAccess>]
module Foo6182 =
    let foo: Foo6182 = Foo6182.Foo Foo6181.foo

    let tryGetFoo (foo: Foo6182) : Foo6181 option =
        match foo with
        | Foo6182.Foo foo -> Some foo
        | Foo6182.Bar -> None
