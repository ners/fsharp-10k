namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo780 =
    | Foo of Foo779
    | Bar

[<RequireQualifiedAccess>]
module Foo780 =
    let foo: Foo780 = Foo780.Foo Foo779.foo

    let tryGetFoo (foo: Foo780) : Foo779 option =
        match foo with
        | Foo780.Foo foo -> Some foo
        | Foo780.Bar -> None
