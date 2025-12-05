namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6822 =
    | Foo of Foo6821
    | Bar

[<RequireQualifiedAccess>]
module Foo6822 =
    let foo: Foo6822 = Foo6822.Foo Foo6821.foo

    let tryGetFoo (foo: Foo6822) : Foo6821 option =
        match foo with
        | Foo6822.Foo foo -> Some foo
        | Foo6822.Bar -> None
