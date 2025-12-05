namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8911 =
    | Foo of Foo8910
    | Bar

[<RequireQualifiedAccess>]
module Foo8911 =
    let foo: Foo8911 = Foo8911.Foo Foo8910.foo

    let tryGetFoo (foo: Foo8911) : Foo8910 option =
        match foo with
        | Foo8911.Foo foo -> Some foo
        | Foo8911.Bar -> None
