namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2106 =
    | Foo of Foo2105
    | Bar

[<RequireQualifiedAccess>]
module Foo2106 =
    let foo: Foo2106 = Foo2106.Foo Foo2105.foo

    let tryGetFoo (foo: Foo2106) : Foo2105 option =
        match foo with
        | Foo2106.Foo foo -> Some foo
        | Foo2106.Bar -> None
