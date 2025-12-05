namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8253 =
    | Foo of Foo8252
    | Bar

[<RequireQualifiedAccess>]
module Foo8253 =
    let foo: Foo8253 = Foo8253.Foo Foo8252.foo

    let tryGetFoo (foo: Foo8253) : Foo8252 option =
        match foo with
        | Foo8253.Foo foo -> Some foo
        | Foo8253.Bar -> None
