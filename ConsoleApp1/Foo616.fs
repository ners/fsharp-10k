namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo616 =
    | Foo of Foo615
    | Bar

[<RequireQualifiedAccess>]
module Foo616 =
    let foo: Foo616 = Foo616.Foo Foo615.foo

    let tryGetFoo (foo: Foo616) : Foo615 option =
        match foo with
        | Foo616.Foo foo -> Some foo
        | Foo616.Bar -> None
