namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8107 =
    | Foo of Foo8106
    | Bar

[<RequireQualifiedAccess>]
module Foo8107 =
    let foo: Foo8107 = Foo8107.Foo Foo8106.foo

    let tryGetFoo (foo: Foo8107) : Foo8106 option =
        match foo with
        | Foo8107.Foo foo -> Some foo
        | Foo8107.Bar -> None
