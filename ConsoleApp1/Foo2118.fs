namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2118 =
    | Foo of Foo2117
    | Bar

[<RequireQualifiedAccess>]
module Foo2118 =
    let foo: Foo2118 = Foo2118.Foo Foo2117.foo

    let tryGetFoo (foo: Foo2118) : Foo2117 option =
        match foo with
        | Foo2118.Foo foo -> Some foo
        | Foo2118.Bar -> None
