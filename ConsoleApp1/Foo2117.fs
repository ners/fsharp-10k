namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2117 =
    | Foo of Foo2116
    | Bar

[<RequireQualifiedAccess>]
module Foo2117 =
    let foo: Foo2117 = Foo2117.Foo Foo2116.foo

    let tryGetFoo (foo: Foo2117) : Foo2116 option =
        match foo with
        | Foo2117.Foo foo -> Some foo
        | Foo2117.Bar -> None
