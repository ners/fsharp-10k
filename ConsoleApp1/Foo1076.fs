namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1076 =
    | Foo of Foo1075
    | Bar

[<RequireQualifiedAccess>]
module Foo1076 =
    let foo: Foo1076 = Foo1076.Foo Foo1075.foo

    let tryGetFoo (foo: Foo1076) : Foo1075 option =
        match foo with
        | Foo1076.Foo foo -> Some foo
        | Foo1076.Bar -> None
