namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8862 =
    | Foo of Foo8861
    | Bar

[<RequireQualifiedAccess>]
module Foo8862 =
    let foo: Foo8862 = Foo8862.Foo Foo8861.foo

    let tryGetFoo (foo: Foo8862) : Foo8861 option =
        match foo with
        | Foo8862.Foo foo -> Some foo
        | Foo8862.Bar -> None
