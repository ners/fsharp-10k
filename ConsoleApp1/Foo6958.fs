namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6958 =
    | Foo of Foo6957
    | Bar

[<RequireQualifiedAccess>]
module Foo6958 =
    let foo: Foo6958 = Foo6958.Foo Foo6957.foo

    let tryGetFoo (foo: Foo6958) : Foo6957 option =
        match foo with
        | Foo6958.Foo foo -> Some foo
        | Foo6958.Bar -> None
