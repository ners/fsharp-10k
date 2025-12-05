namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6487 =
    | Foo of Foo6486
    | Bar

[<RequireQualifiedAccess>]
module Foo6487 =
    let foo: Foo6487 = Foo6487.Foo Foo6486.foo

    let tryGetFoo (foo: Foo6487) : Foo6486 option =
        match foo with
        | Foo6487.Foo foo -> Some foo
        | Foo6487.Bar -> None
