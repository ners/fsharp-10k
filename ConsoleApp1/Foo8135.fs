namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8135 =
    | Foo of Foo8134
    | Bar

[<RequireQualifiedAccess>]
module Foo8135 =
    let foo: Foo8135 = Foo8135.Foo Foo8134.foo

    let tryGetFoo (foo: Foo8135) : Foo8134 option =
        match foo with
        | Foo8135.Foo foo -> Some foo
        | Foo8135.Bar -> None
