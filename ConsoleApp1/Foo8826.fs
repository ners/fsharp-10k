namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8826 =
    | Foo of Foo8825
    | Bar

[<RequireQualifiedAccess>]
module Foo8826 =
    let foo: Foo8826 = Foo8826.Foo Foo8825.foo

    let tryGetFoo (foo: Foo8826) : Foo8825 option =
        match foo with
        | Foo8826.Foo foo -> Some foo
        | Foo8826.Bar -> None
