namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8616 =
    | Foo of Foo8615
    | Bar

[<RequireQualifiedAccess>]
module Foo8616 =
    let foo: Foo8616 = Foo8616.Foo Foo8615.foo

    let tryGetFoo (foo: Foo8616) : Foo8615 option =
        match foo with
        | Foo8616.Foo foo -> Some foo
        | Foo8616.Bar -> None
