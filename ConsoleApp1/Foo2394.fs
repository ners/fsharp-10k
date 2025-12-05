namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2394 =
    | Foo of Foo2393
    | Bar

[<RequireQualifiedAccess>]
module Foo2394 =
    let foo: Foo2394 = Foo2394.Foo Foo2393.foo

    let tryGetFoo (foo: Foo2394) : Foo2393 option =
        match foo with
        | Foo2394.Foo foo -> Some foo
        | Foo2394.Bar -> None
