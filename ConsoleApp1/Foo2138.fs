namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2138 =
    | Foo of Foo2137
    | Bar

[<RequireQualifiedAccess>]
module Foo2138 =
    let foo: Foo2138 = Foo2138.Foo Foo2137.foo

    let tryGetFoo (foo: Foo2138) : Foo2137 option =
        match foo with
        | Foo2138.Foo foo -> Some foo
        | Foo2138.Bar -> None
