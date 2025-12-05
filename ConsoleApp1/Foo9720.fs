namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9720 =
    | Foo of Foo9719
    | Bar

[<RequireQualifiedAccess>]
module Foo9720 =
    let foo: Foo9720 = Foo9720.Foo Foo9719.foo

    let tryGetFoo (foo: Foo9720) : Foo9719 option =
        match foo with
        | Foo9720.Foo foo -> Some foo
        | Foo9720.Bar -> None
