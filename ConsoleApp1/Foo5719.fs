namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5719 =
    | Foo of Foo5718
    | Bar

[<RequireQualifiedAccess>]
module Foo5719 =
    let foo: Foo5719 = Foo5719.Foo Foo5718.foo

    let tryGetFoo (foo: Foo5719) : Foo5718 option =
        match foo with
        | Foo5719.Foo foo -> Some foo
        | Foo5719.Bar -> None
