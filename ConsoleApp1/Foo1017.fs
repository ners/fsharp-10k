namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1017 =
    | Foo of Foo1016
    | Bar

[<RequireQualifiedAccess>]
module Foo1017 =
    let foo: Foo1017 = Foo1017.Foo Foo1016.foo

    let tryGetFoo (foo: Foo1017) : Foo1016 option =
        match foo with
        | Foo1017.Foo foo -> Some foo
        | Foo1017.Bar -> None
