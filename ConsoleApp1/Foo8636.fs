namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8636 =
    | Foo of Foo8635
    | Bar

[<RequireQualifiedAccess>]
module Foo8636 =
    let foo: Foo8636 = Foo8636.Foo Foo8635.foo

    let tryGetFoo (foo: Foo8636) : Foo8635 option =
        match foo with
        | Foo8636.Foo foo -> Some foo
        | Foo8636.Bar -> None
