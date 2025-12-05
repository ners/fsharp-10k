namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8258 =
    | Foo of Foo8257
    | Bar

[<RequireQualifiedAccess>]
module Foo8258 =
    let foo: Foo8258 = Foo8258.Foo Foo8257.foo

    let tryGetFoo (foo: Foo8258) : Foo8257 option =
        match foo with
        | Foo8258.Foo foo -> Some foo
        | Foo8258.Bar -> None
