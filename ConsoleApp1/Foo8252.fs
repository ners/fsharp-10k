namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8252 =
    | Foo of Foo8251
    | Bar

[<RequireQualifiedAccess>]
module Foo8252 =
    let foo: Foo8252 = Foo8252.Foo Foo8251.foo

    let tryGetFoo (foo: Foo8252) : Foo8251 option =
        match foo with
        | Foo8252.Foo foo -> Some foo
        | Foo8252.Bar -> None
