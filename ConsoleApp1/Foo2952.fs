namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2952 =
    | Foo of Foo2951
    | Bar

[<RequireQualifiedAccess>]
module Foo2952 =
    let foo: Foo2952 = Foo2952.Foo Foo2951.foo

    let tryGetFoo (foo: Foo2952) : Foo2951 option =
        match foo with
        | Foo2952.Foo foo -> Some foo
        | Foo2952.Bar -> None
