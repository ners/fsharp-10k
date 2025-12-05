namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1107 =
    | Foo of Foo1106
    | Bar

[<RequireQualifiedAccess>]
module Foo1107 =
    let foo: Foo1107 = Foo1107.Foo Foo1106.foo

    let tryGetFoo (foo: Foo1107) : Foo1106 option =
        match foo with
        | Foo1107.Foo foo -> Some foo
        | Foo1107.Bar -> None
