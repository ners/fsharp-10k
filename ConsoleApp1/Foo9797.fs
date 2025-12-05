namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9797 =
    | Foo of Foo9796
    | Bar

[<RequireQualifiedAccess>]
module Foo9797 =
    let foo: Foo9797 = Foo9797.Foo Foo9796.foo

    let tryGetFoo (foo: Foo9797) : Foo9796 option =
        match foo with
        | Foo9797.Foo foo -> Some foo
        | Foo9797.Bar -> None
