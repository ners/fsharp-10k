namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9078 =
    | Foo of Foo9077
    | Bar

[<RequireQualifiedAccess>]
module Foo9078 =
    let foo: Foo9078 = Foo9078.Foo Foo9077.foo

    let tryGetFoo (foo: Foo9078) : Foo9077 option =
        match foo with
        | Foo9078.Foo foo -> Some foo
        | Foo9078.Bar -> None
