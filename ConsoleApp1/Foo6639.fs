namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6639 =
    | Foo of Foo6638
    | Bar

[<RequireQualifiedAccess>]
module Foo6639 =
    let foo: Foo6639 = Foo6639.Foo Foo6638.foo

    let tryGetFoo (foo: Foo6639) : Foo6638 option =
        match foo with
        | Foo6639.Foo foo -> Some foo
        | Foo6639.Bar -> None
