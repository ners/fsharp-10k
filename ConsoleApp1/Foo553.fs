namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo553 =
    | Foo of Foo552
    | Bar

[<RequireQualifiedAccess>]
module Foo553 =
    let foo: Foo553 = Foo553.Foo Foo552.foo

    let tryGetFoo (foo: Foo553) : Foo552 option =
        match foo with
        | Foo553.Foo foo -> Some foo
        | Foo553.Bar -> None
