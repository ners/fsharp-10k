namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2415 =
    | Foo of Foo2414
    | Bar

[<RequireQualifiedAccess>]
module Foo2415 =
    let foo: Foo2415 = Foo2415.Foo Foo2414.foo

    let tryGetFoo (foo: Foo2415) : Foo2414 option =
        match foo with
        | Foo2415.Foo foo -> Some foo
        | Foo2415.Bar -> None
