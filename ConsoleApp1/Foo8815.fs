namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8815 =
    | Foo of Foo8814
    | Bar

[<RequireQualifiedAccess>]
module Foo8815 =
    let foo: Foo8815 = Foo8815.Foo Foo8814.foo

    let tryGetFoo (foo: Foo8815) : Foo8814 option =
        match foo with
        | Foo8815.Foo foo -> Some foo
        | Foo8815.Bar -> None
