namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8440 =
    | Foo of Foo8439
    | Bar

[<RequireQualifiedAccess>]
module Foo8440 =
    let foo: Foo8440 = Foo8440.Foo Foo8439.foo

    let tryGetFoo (foo: Foo8440) : Foo8439 option =
        match foo with
        | Foo8440.Foo foo -> Some foo
        | Foo8440.Bar -> None
