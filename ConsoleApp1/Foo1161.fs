namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1161 =
    | Foo of Foo1160
    | Bar

[<RequireQualifiedAccess>]
module Foo1161 =
    let foo: Foo1161 = Foo1161.Foo Foo1160.foo

    let tryGetFoo (foo: Foo1161) : Foo1160 option =
        match foo with
        | Foo1161.Foo foo -> Some foo
        | Foo1161.Bar -> None
