namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo540 =
    | Foo of Foo539
    | Bar

[<RequireQualifiedAccess>]
module Foo540 =
    let foo: Foo540 = Foo540.Foo Foo539.foo

    let tryGetFoo (foo: Foo540) : Foo539 option =
        match foo with
        | Foo540.Foo foo -> Some foo
        | Foo540.Bar -> None
