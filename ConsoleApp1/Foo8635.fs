namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8635 =
    | Foo of Foo8634
    | Bar

[<RequireQualifiedAccess>]
module Foo8635 =
    let foo: Foo8635 = Foo8635.Foo Foo8634.foo

    let tryGetFoo (foo: Foo8635) : Foo8634 option =
        match foo with
        | Foo8635.Foo foo -> Some foo
        | Foo8635.Bar -> None
