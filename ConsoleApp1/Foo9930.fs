namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9930 =
    | Foo of Foo9929
    | Bar

[<RequireQualifiedAccess>]
module Foo9930 =
    let foo: Foo9930 = Foo9930.Foo Foo9929.foo

    let tryGetFoo (foo: Foo9930) : Foo9929 option =
        match foo with
        | Foo9930.Foo foo -> Some foo
        | Foo9930.Bar -> None
