namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1133 =
    | Foo of Foo1132
    | Bar

[<RequireQualifiedAccess>]
module Foo1133 =
    let foo: Foo1133 = Foo1133.Foo Foo1132.foo

    let tryGetFoo (foo: Foo1133) : Foo1132 option =
        match foo with
        | Foo1133.Foo foo -> Some foo
        | Foo1133.Bar -> None
