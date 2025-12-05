namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo136 =
    | Foo of Foo135
    | Bar

[<RequireQualifiedAccess>]
module Foo136 =
    let foo: Foo136 = Foo136.Foo Foo135.foo

    let tryGetFoo (foo: Foo136) : Foo135 option =
        match foo with
        | Foo136.Foo foo -> Some foo
        | Foo136.Bar -> None
