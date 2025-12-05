namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2183 =
    | Foo of Foo2182
    | Bar

[<RequireQualifiedAccess>]
module Foo2183 =
    let foo: Foo2183 = Foo2183.Foo Foo2182.foo

    let tryGetFoo (foo: Foo2183) : Foo2182 option =
        match foo with
        | Foo2183.Foo foo -> Some foo
        | Foo2183.Bar -> None
