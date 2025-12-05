namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2894 =
    | Foo of Foo2893
    | Bar

[<RequireQualifiedAccess>]
module Foo2894 =
    let foo: Foo2894 = Foo2894.Foo Foo2893.foo

    let tryGetFoo (foo: Foo2894) : Foo2893 option =
        match foo with
        | Foo2894.Foo foo -> Some foo
        | Foo2894.Bar -> None
