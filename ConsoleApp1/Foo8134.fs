namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8134 =
    | Foo of Foo8133
    | Bar

[<RequireQualifiedAccess>]
module Foo8134 =
    let foo: Foo8134 = Foo8134.Foo Foo8133.foo

    let tryGetFoo (foo: Foo8134) : Foo8133 option =
        match foo with
        | Foo8134.Foo foo -> Some foo
        | Foo8134.Bar -> None
