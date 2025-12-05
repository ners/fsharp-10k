namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2425 =
    | Foo of Foo2424
    | Bar

[<RequireQualifiedAccess>]
module Foo2425 =
    let foo: Foo2425 = Foo2425.Foo Foo2424.foo

    let tryGetFoo (foo: Foo2425) : Foo2424 option =
        match foo with
        | Foo2425.Foo foo -> Some foo
        | Foo2425.Bar -> None
