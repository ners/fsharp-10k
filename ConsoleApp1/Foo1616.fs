namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1616 =
    | Foo of Foo1615
    | Bar

[<RequireQualifiedAccess>]
module Foo1616 =
    let foo: Foo1616 = Foo1616.Foo Foo1615.foo

    let tryGetFoo (foo: Foo1616) : Foo1615 option =
        match foo with
        | Foo1616.Foo foo -> Some foo
        | Foo1616.Bar -> None
