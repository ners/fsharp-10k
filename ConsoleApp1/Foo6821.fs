namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6821 =
    | Foo of Foo6820
    | Bar

[<RequireQualifiedAccess>]
module Foo6821 =
    let foo: Foo6821 = Foo6821.Foo Foo6820.foo

    let tryGetFoo (foo: Foo6821) : Foo6820 option =
        match foo with
        | Foo6821.Foo foo -> Some foo
        | Foo6821.Bar -> None
