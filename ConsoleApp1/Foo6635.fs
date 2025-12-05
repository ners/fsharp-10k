namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6635 =
    | Foo of Foo6634
    | Bar

[<RequireQualifiedAccess>]
module Foo6635 =
    let foo: Foo6635 = Foo6635.Foo Foo6634.foo

    let tryGetFoo (foo: Foo6635) : Foo6634 option =
        match foo with
        | Foo6635.Foo foo -> Some foo
        | Foo6635.Bar -> None
