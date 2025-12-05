namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1118 =
    | Foo of Foo1117
    | Bar

[<RequireQualifiedAccess>]
module Foo1118 =
    let foo: Foo1118 = Foo1118.Foo Foo1117.foo

    let tryGetFoo (foo: Foo1118) : Foo1117 option =
        match foo with
        | Foo1118.Foo foo -> Some foo
        | Foo1118.Bar -> None
