namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6277 =
    | Foo of Foo6276
    | Bar

[<RequireQualifiedAccess>]
module Foo6277 =
    let foo: Foo6277 = Foo6277.Foo Foo6276.foo

    let tryGetFoo (foo: Foo6277) : Foo6276 option =
        match foo with
        | Foo6277.Foo foo -> Some foo
        | Foo6277.Bar -> None
