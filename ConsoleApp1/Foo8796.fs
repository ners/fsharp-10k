namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8796 =
    | Foo of Foo8795
    | Bar

[<RequireQualifiedAccess>]
module Foo8796 =
    let foo: Foo8796 = Foo8796.Foo Foo8795.foo

    let tryGetFoo (foo: Foo8796) : Foo8795 option =
        match foo with
        | Foo8796.Foo foo -> Some foo
        | Foo8796.Bar -> None
