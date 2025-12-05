namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9616 =
    | Foo of Foo9615
    | Bar

[<RequireQualifiedAccess>]
module Foo9616 =
    let foo: Foo9616 = Foo9616.Foo Foo9615.foo

    let tryGetFoo (foo: Foo9616) : Foo9615 option =
        match foo with
        | Foo9616.Foo foo -> Some foo
        | Foo9616.Bar -> None
