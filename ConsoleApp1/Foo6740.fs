namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6740 =
    | Foo of Foo6739
    | Bar

[<RequireQualifiedAccess>]
module Foo6740 =
    let foo: Foo6740 = Foo6740.Foo Foo6739.foo

    let tryGetFoo (foo: Foo6740) : Foo6739 option =
        match foo with
        | Foo6740.Foo foo -> Some foo
        | Foo6740.Bar -> None
