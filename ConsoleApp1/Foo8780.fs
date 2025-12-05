namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8780 =
    | Foo of Foo8779
    | Bar

[<RequireQualifiedAccess>]
module Foo8780 =
    let foo: Foo8780 = Foo8780.Foo Foo8779.foo

    let tryGetFoo (foo: Foo8780) : Foo8779 option =
        match foo with
        | Foo8780.Foo foo -> Some foo
        | Foo8780.Bar -> None
