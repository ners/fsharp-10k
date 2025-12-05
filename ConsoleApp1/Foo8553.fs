namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8553 =
    | Foo of Foo8552
    | Bar

[<RequireQualifiedAccess>]
module Foo8553 =
    let foo: Foo8553 = Foo8553.Foo Foo8552.foo

    let tryGetFoo (foo: Foo8553) : Foo8552 option =
        match foo with
        | Foo8553.Foo foo -> Some foo
        | Foo8553.Bar -> None
