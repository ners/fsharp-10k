namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8115 =
    | Foo of Foo8114
    | Bar

[<RequireQualifiedAccess>]
module Foo8115 =
    let foo: Foo8115 = Foo8115.Foo Foo8114.foo

    let tryGetFoo (foo: Foo8115) : Foo8114 option =
        match foo with
        | Foo8115.Foo foo -> Some foo
        | Foo8115.Bar -> None
