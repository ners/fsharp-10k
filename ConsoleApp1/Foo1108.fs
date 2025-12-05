namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1108 =
    | Foo of Foo1107
    | Bar

[<RequireQualifiedAccess>]
module Foo1108 =
    let foo: Foo1108 = Foo1108.Foo Foo1107.foo

    let tryGetFoo (foo: Foo1108) : Foo1107 option =
        match foo with
        | Foo1108.Foo foo -> Some foo
        | Foo1108.Bar -> None
