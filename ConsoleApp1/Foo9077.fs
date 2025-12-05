namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9077 =
    | Foo of Foo9076
    | Bar

[<RequireQualifiedAccess>]
module Foo9077 =
    let foo: Foo9077 = Foo9077.Foo Foo9076.foo

    let tryGetFoo (foo: Foo9077) : Foo9076 option =
        match foo with
        | Foo9077.Foo foo -> Some foo
        | Foo9077.Bar -> None
