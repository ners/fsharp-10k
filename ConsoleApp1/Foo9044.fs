namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9044 =
    | Foo of Foo9043
    | Bar

[<RequireQualifiedAccess>]
module Foo9044 =
    let foo: Foo9044 = Foo9044.Foo Foo9043.foo

    let tryGetFoo (foo: Foo9044) : Foo9043 option =
        match foo with
        | Foo9044.Foo foo -> Some foo
        | Foo9044.Bar -> None
