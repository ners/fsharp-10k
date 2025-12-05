namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6959 =
    | Foo of Foo6958
    | Bar

[<RequireQualifiedAccess>]
module Foo6959 =
    let foo: Foo6959 = Foo6959.Foo Foo6958.foo

    let tryGetFoo (foo: Foo6959) : Foo6958 option =
        match foo with
        | Foo6959.Foo foo -> Some foo
        | Foo6959.Bar -> None
