namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6760 =
    | Foo of Foo6759
    | Bar

[<RequireQualifiedAccess>]
module Foo6760 =
    let foo: Foo6760 = Foo6760.Foo Foo6759.foo

    let tryGetFoo (foo: Foo6760) : Foo6759 option =
        match foo with
        | Foo6760.Foo foo -> Some foo
        | Foo6760.Bar -> None
