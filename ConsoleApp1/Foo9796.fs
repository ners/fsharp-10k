namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9796 =
    | Foo of Foo9795
    | Bar

[<RequireQualifiedAccess>]
module Foo9796 =
    let foo: Foo9796 = Foo9796.Foo Foo9795.foo

    let tryGetFoo (foo: Foo9796) : Foo9795 option =
        match foo with
        | Foo9796.Foo foo -> Some foo
        | Foo9796.Bar -> None
