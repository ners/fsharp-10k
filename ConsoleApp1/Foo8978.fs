namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8978 =
    | Foo of Foo8977
    | Bar

[<RequireQualifiedAccess>]
module Foo8978 =
    let foo: Foo8978 = Foo8978.Foo Foo8977.foo

    let tryGetFoo (foo: Foo8978) : Foo8977 option =
        match foo with
        | Foo8978.Foo foo -> Some foo
        | Foo8978.Bar -> None
