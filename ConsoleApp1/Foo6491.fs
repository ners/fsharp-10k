namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6491 =
    | Foo of Foo6490
    | Bar

[<RequireQualifiedAccess>]
module Foo6491 =
    let foo: Foo6491 = Foo6491.Foo Foo6490.foo

    let tryGetFoo (foo: Foo6491) : Foo6490 option =
        match foo with
        | Foo6491.Foo foo -> Some foo
        | Foo6491.Bar -> None
