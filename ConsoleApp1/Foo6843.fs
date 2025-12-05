namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6843 =
    | Foo of Foo6842
    | Bar

[<RequireQualifiedAccess>]
module Foo6843 =
    let foo: Foo6843 = Foo6843.Foo Foo6842.foo

    let tryGetFoo (foo: Foo6843) : Foo6842 option =
        match foo with
        | Foo6843.Foo foo -> Some foo
        | Foo6843.Bar -> None
