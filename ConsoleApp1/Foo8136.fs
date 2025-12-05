namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8136 =
    | Foo of Foo8135
    | Bar

[<RequireQualifiedAccess>]
module Foo8136 =
    let foo: Foo8136 = Foo8136.Foo Foo8135.foo

    let tryGetFoo (foo: Foo8136) : Foo8135 option =
        match foo with
        | Foo8136.Foo foo -> Some foo
        | Foo8136.Bar -> None
