namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8235 =
    | Foo of Foo8234
    | Bar

[<RequireQualifiedAccess>]
module Foo8235 =
    let foo: Foo8235 = Foo8235.Foo Foo8234.foo

    let tryGetFoo (foo: Foo8235) : Foo8234 option =
        match foo with
        | Foo8235.Foo foo -> Some foo
        | Foo8235.Bar -> None
