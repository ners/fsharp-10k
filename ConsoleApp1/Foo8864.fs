namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8864 =
    | Foo of Foo8863
    | Bar

[<RequireQualifiedAccess>]
module Foo8864 =
    let foo: Foo8864 = Foo8864.Foo Foo8863.foo

    let tryGetFoo (foo: Foo8864) : Foo8863 option =
        match foo with
        | Foo8864.Foo foo -> Some foo
        | Foo8864.Bar -> None
