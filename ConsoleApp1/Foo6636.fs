namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6636 =
    | Foo of Foo6635
    | Bar

[<RequireQualifiedAccess>]
module Foo6636 =
    let foo: Foo6636 = Foo6636.Foo Foo6635.foo

    let tryGetFoo (foo: Foo6636) : Foo6635 option =
        match foo with
        | Foo6636.Foo foo -> Some foo
        | Foo6636.Bar -> None
