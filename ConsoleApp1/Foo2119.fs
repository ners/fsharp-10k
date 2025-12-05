namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2119 =
    | Foo of Foo2118
    | Bar

[<RequireQualifiedAccess>]
module Foo2119 =
    let foo: Foo2119 = Foo2119.Foo Foo2118.foo

    let tryGetFoo (foo: Foo2119) : Foo2118 option =
        match foo with
        | Foo2119.Foo foo -> Some foo
        | Foo2119.Bar -> None
