namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9040 =
    | Foo of Foo9039
    | Bar

[<RequireQualifiedAccess>]
module Foo9040 =
    let foo: Foo9040 = Foo9040.Foo Foo9039.foo

    let tryGetFoo (foo: Foo9040) : Foo9039 option =
        match foo with
        | Foo9040.Foo foo -> Some foo
        | Foo9040.Bar -> None
