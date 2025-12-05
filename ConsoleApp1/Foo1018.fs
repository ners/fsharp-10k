namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1018 =
    | Foo of Foo1017
    | Bar

[<RequireQualifiedAccess>]
module Foo1018 =
    let foo: Foo1018 = Foo1018.Foo Foo1017.foo

    let tryGetFoo (foo: Foo1018) : Foo1017 option =
        match foo with
        | Foo1018.Foo foo -> Some foo
        | Foo1018.Bar -> None
