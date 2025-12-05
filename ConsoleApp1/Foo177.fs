namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo177 =
    | Foo of Foo176
    | Bar

[<RequireQualifiedAccess>]
module Foo177 =
    let foo: Foo177 = Foo177.Foo Foo176.foo

    let tryGetFoo (foo: Foo177) : Foo176 option =
        match foo with
        | Foo177.Foo foo -> Some foo
        | Foo177.Bar -> None
