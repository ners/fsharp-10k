namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8402 =
    | Foo of Foo8401
    | Bar

[<RequireQualifiedAccess>]
module Foo8402 =
    let foo: Foo8402 = Foo8402.Foo Foo8401.foo

    let tryGetFoo (foo: Foo8402) : Foo8401 option =
        match foo with
        | Foo8402.Foo foo -> Some foo
        | Foo8402.Bar -> None
