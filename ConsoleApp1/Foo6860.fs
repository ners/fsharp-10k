namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6860 =
    | Foo of Foo6859
    | Bar

[<RequireQualifiedAccess>]
module Foo6860 =
    let foo: Foo6860 = Foo6860.Foo Foo6859.foo

    let tryGetFoo (foo: Foo6860) : Foo6859 option =
        match foo with
        | Foo6860.Foo foo -> Some foo
        | Foo6860.Bar -> None
