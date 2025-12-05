namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1088 =
    | Foo of Foo1087
    | Bar

[<RequireQualifiedAccess>]
module Foo1088 =
    let foo: Foo1088 = Foo1088.Foo Foo1087.foo

    let tryGetFoo (foo: Foo1088) : Foo1087 option =
        match foo with
        | Foo1088.Foo foo -> Some foo
        | Foo1088.Bar -> None
