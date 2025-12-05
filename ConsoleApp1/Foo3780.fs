namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3780 =
    | Foo of Foo3779
    | Bar

[<RequireQualifiedAccess>]
module Foo3780 =
    let foo: Foo3780 = Foo3780.Foo Foo3779.foo

    let tryGetFoo (foo: Foo3780) : Foo3779 option =
        match foo with
        | Foo3780.Foo foo -> Some foo
        | Foo3780.Bar -> None
