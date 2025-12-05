namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9994 =
    | Foo of Foo9993
    | Bar

[<RequireQualifiedAccess>]
module Foo9994 =
    let foo: Foo9994 = Foo9994.Foo Foo9993.foo

    let tryGetFoo (foo: Foo9994) : Foo9993 option =
        match foo with
        | Foo9994.Foo foo -> Some foo
        | Foo9994.Bar -> None
