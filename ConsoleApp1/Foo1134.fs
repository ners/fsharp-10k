namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1134 =
    | Foo of Foo1133
    | Bar

[<RequireQualifiedAccess>]
module Foo1134 =
    let foo: Foo1134 = Foo1134.Foo Foo1133.foo

    let tryGetFoo (foo: Foo1134) : Foo1133 option =
        match foo with
        | Foo1134.Foo foo -> Some foo
        | Foo1134.Bar -> None
