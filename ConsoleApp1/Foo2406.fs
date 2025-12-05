namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2406 =
    | Foo of Foo2405
    | Bar

[<RequireQualifiedAccess>]
module Foo2406 =
    let foo: Foo2406 = Foo2406.Foo Foo2405.foo

    let tryGetFoo (foo: Foo2406) : Foo2405 option =
        match foo with
        | Foo2406.Foo foo -> Some foo
        | Foo2406.Bar -> None
