namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8814 =
    | Foo of Foo8813
    | Bar

[<RequireQualifiedAccess>]
module Foo8814 =
    let foo: Foo8814 = Foo8814.Foo Foo8813.foo

    let tryGetFoo (foo: Foo8814) : Foo8813 option =
        match foo with
        | Foo8814.Foo foo -> Some foo
        | Foo8814.Bar -> None
