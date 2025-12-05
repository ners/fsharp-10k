namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1780 =
    | Foo of Foo1779
    | Bar

[<RequireQualifiedAccess>]
module Foo1780 =
    let foo: Foo1780 = Foo1780.Foo Foo1779.foo

    let tryGetFoo (foo: Foo1780) : Foo1779 option =
        match foo with
        | Foo1780.Foo foo -> Some foo
        | Foo1780.Bar -> None
