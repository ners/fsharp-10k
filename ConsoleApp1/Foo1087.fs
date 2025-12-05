namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1087 =
    | Foo of Foo1086
    | Bar

[<RequireQualifiedAccess>]
module Foo1087 =
    let foo: Foo1087 = Foo1087.Foo Foo1086.foo

    let tryGetFoo (foo: Foo1087) : Foo1086 option =
        match foo with
        | Foo1087.Foo foo -> Some foo
        | Foo1087.Bar -> None
