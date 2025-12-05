namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6278 =
    | Foo of Foo6277
    | Bar

[<RequireQualifiedAccess>]
module Foo6278 =
    let foo: Foo6278 = Foo6278.Foo Foo6277.foo

    let tryGetFoo (foo: Foo6278) : Foo6277 option =
        match foo with
        | Foo6278.Foo foo -> Some foo
        | Foo6278.Bar -> None
