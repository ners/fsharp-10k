namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9854 =
    | Foo of Foo9853
    | Bar

[<RequireQualifiedAccess>]
module Foo9854 =
    let foo: Foo9854 = Foo9854.Foo Foo9853.foo

    let tryGetFoo (foo: Foo9854) : Foo9853 option =
        match foo with
        | Foo9854.Foo foo -> Some foo
        | Foo9854.Bar -> None
