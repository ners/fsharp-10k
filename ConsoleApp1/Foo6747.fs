namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6747 =
    | Foo of Foo6746
    | Bar

[<RequireQualifiedAccess>]
module Foo6747 =
    let foo: Foo6747 = Foo6747.Foo Foo6746.foo

    let tryGetFoo (foo: Foo6747) : Foo6746 option =
        match foo with
        | Foo6747.Foo foo -> Some foo
        | Foo6747.Bar -> None
