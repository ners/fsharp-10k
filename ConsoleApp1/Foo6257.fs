namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6257 =
    | Foo of Foo6256
    | Bar

[<RequireQualifiedAccess>]
module Foo6257 =
    let foo: Foo6257 = Foo6257.Foo Foo6256.foo

    let tryGetFoo (foo: Foo6257) : Foo6256 option =
        match foo with
        | Foo6257.Foo foo -> Some foo
        | Foo6257.Bar -> None
