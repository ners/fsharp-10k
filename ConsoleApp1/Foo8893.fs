namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8893 =
    | Foo of Foo8892
    | Bar

[<RequireQualifiedAccess>]
module Foo8893 =
    let foo: Foo8893 = Foo8893.Foo Foo8892.foo

    let tryGetFoo (foo: Foo8893) : Foo8892 option =
        match foo with
        | Foo8893.Foo foo -> Some foo
        | Foo8893.Bar -> None
