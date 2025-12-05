namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4616 =
    | Foo of Foo4615
    | Bar

[<RequireQualifiedAccess>]
module Foo4616 =
    let foo: Foo4616 = Foo4616.Foo Foo4615.foo

    let tryGetFoo (foo: Foo4616) : Foo4615 option =
        match foo with
        | Foo4616.Foo foo -> Some foo
        | Foo4616.Bar -> None
