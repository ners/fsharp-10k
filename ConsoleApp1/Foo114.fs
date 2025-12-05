namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo114 =
    | Foo of Foo113
    | Bar

[<RequireQualifiedAccess>]
module Foo114 =
    let foo: Foo114 = Foo114.Foo Foo113.foo

    let tryGetFoo (foo: Foo114) : Foo113 option =
        match foo with
        | Foo114.Foo foo -> Some foo
        | Foo114.Bar -> None
