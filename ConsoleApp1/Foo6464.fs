namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6464 =
    | Foo of Foo6463
    | Bar

[<RequireQualifiedAccess>]
module Foo6464 =
    let foo: Foo6464 = Foo6464.Foo Foo6463.foo

    let tryGetFoo (foo: Foo6464) : Foo6463 option =
        match foo with
        | Foo6464.Foo foo -> Some foo
        | Foo6464.Bar -> None
