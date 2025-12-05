namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8565 =
    | Foo of Foo8564
    | Bar

[<RequireQualifiedAccess>]
module Foo8565 =
    let foo: Foo8565 = Foo8565.Foo Foo8564.foo

    let tryGetFoo (foo: Foo8565) : Foo8564 option =
        match foo with
        | Foo8565.Foo foo -> Some foo
        | Foo8565.Bar -> None
