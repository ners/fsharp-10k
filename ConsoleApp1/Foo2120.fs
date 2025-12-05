namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2120 =
    | Foo of Foo2119
    | Bar

[<RequireQualifiedAccess>]
module Foo2120 =
    let foo: Foo2120 = Foo2120.Foo Foo2119.foo

    let tryGetFoo (foo: Foo2120) : Foo2119 option =
        match foo with
        | Foo2120.Foo foo -> Some foo
        | Foo2120.Bar -> None
