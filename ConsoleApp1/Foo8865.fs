namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8865 =
    | Foo of Foo8864
    | Bar

[<RequireQualifiedAccess>]
module Foo8865 =
    let foo: Foo8865 = Foo8865.Foo Foo8864.foo

    let tryGetFoo (foo: Foo8865) : Foo8864 option =
        match foo with
        | Foo8865.Foo foo -> Some foo
        | Foo8865.Bar -> None
