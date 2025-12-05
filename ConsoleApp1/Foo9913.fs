namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9913 =
    | Foo of Foo9912
    | Bar

[<RequireQualifiedAccess>]
module Foo9913 =
    let foo: Foo9913 = Foo9913.Foo Foo9912.foo

    let tryGetFoo (foo: Foo9913) : Foo9912 option =
        match foo with
        | Foo9913.Foo foo -> Some foo
        | Foo9913.Bar -> None
