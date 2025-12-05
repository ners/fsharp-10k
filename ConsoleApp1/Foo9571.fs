namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9571 =
    | Foo of Foo9570
    | Bar

[<RequireQualifiedAccess>]
module Foo9571 =
    let foo: Foo9571 = Foo9571.Foo Foo9570.foo

    let tryGetFoo (foo: Foo9571) : Foo9570 option =
        match foo with
        | Foo9571.Foo foo -> Some foo
        | Foo9571.Bar -> None
