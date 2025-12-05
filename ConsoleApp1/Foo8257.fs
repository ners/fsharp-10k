namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8257 =
    | Foo of Foo8256
    | Bar

[<RequireQualifiedAccess>]
module Foo8257 =
    let foo: Foo8257 = Foo8257.Foo Foo8256.foo

    let tryGetFoo (foo: Foo8257) : Foo8256 option =
        match foo with
        | Foo8257.Foo foo -> Some foo
        | Foo8257.Bar -> None
