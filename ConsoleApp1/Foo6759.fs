namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6759 =
    | Foo of Foo6758
    | Bar

[<RequireQualifiedAccess>]
module Foo6759 =
    let foo: Foo6759 = Foo6759.Foo Foo6758.foo

    let tryGetFoo (foo: Foo6759) : Foo6758 option =
        match foo with
        | Foo6759.Foo foo -> Some foo
        | Foo6759.Bar -> None
