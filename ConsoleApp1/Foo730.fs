namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo730 =
    | Foo of Foo729
    | Bar

[<RequireQualifiedAccess>]
module Foo730 =
    let foo: Foo730 = Foo730.Foo Foo729.foo

    let tryGetFoo (foo: Foo730) : Foo729 option =
        match foo with
        | Foo730.Foo foo -> Some foo
        | Foo730.Bar -> None
