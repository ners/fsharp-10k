namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6780 =
    | Foo of Foo6779
    | Bar

[<RequireQualifiedAccess>]
module Foo6780 =
    let foo: Foo6780 = Foo6780.Foo Foo6779.foo

    let tryGetFoo (foo: Foo6780) : Foo6779 option =
        match foo with
        | Foo6780.Foo foo -> Some foo
        | Foo6780.Bar -> None
