namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2719 =
    | Foo of Foo2718
    | Bar

[<RequireQualifiedAccess>]
module Foo2719 =
    let foo: Foo2719 = Foo2719.Foo Foo2718.foo

    let tryGetFoo (foo: Foo2719) : Foo2718 option =
        match foo with
        | Foo2719.Foo foo -> Some foo
        | Foo2719.Bar -> None
