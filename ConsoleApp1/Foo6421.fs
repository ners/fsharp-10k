namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6421 =
    | Foo of Foo6420
    | Bar

[<RequireQualifiedAccess>]
module Foo6421 =
    let foo: Foo6421 = Foo6421.Foo Foo6420.foo

    let tryGetFoo (foo: Foo6421) : Foo6420 option =
        match foo with
        | Foo6421.Foo foo -> Some foo
        | Foo6421.Bar -> None
