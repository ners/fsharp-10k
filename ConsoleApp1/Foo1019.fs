namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1019 =
    | Foo of Foo1018
    | Bar

[<RequireQualifiedAccess>]
module Foo1019 =
    let foo: Foo1019 = Foo1019.Foo Foo1018.foo

    let tryGetFoo (foo: Foo1019) : Foo1018 option =
        match foo with
        | Foo1019.Foo foo -> Some foo
        | Foo1019.Bar -> None
