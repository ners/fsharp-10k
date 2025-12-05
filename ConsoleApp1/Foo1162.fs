namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1162 =
    | Foo of Foo1161
    | Bar

[<RequireQualifiedAccess>]
module Foo1162 =
    let foo: Foo1162 = Foo1162.Foo Foo1161.foo

    let tryGetFoo (foo: Foo1162) : Foo1161 option =
        match foo with
        | Foo1162.Foo foo -> Some foo
        | Foo1162.Bar -> None
