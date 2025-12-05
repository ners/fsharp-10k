namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9716 =
    | Foo of Foo9715
    | Bar

[<RequireQualifiedAccess>]
module Foo9716 =
    let foo: Foo9716 = Foo9716.Foo Foo9715.foo

    let tryGetFoo (foo: Foo9716) : Foo9715 option =
        match foo with
        | Foo9716.Foo foo -> Some foo
        | Foo9716.Bar -> None
