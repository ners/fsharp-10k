namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8158 =
    | Foo of Foo8157
    | Bar

[<RequireQualifiedAccess>]
module Foo8158 =
    let foo: Foo8158 = Foo8158.Foo Foo8157.foo

    let tryGetFoo (foo: Foo8158) : Foo8157 option =
        match foo with
        | Foo8158.Foo foo -> Some foo
        | Foo8158.Bar -> None
