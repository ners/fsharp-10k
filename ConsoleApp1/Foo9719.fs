namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9719 =
    | Foo of Foo9718
    | Bar

[<RequireQualifiedAccess>]
module Foo9719 =
    let foo: Foo9719 = Foo9719.Foo Foo9718.foo

    let tryGetFoo (foo: Foo9719) : Foo9718 option =
        match foo with
        | Foo9719.Foo foo -> Some foo
        | Foo9719.Bar -> None
