namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9682 =
    | Foo of Foo9681
    | Bar

[<RequireQualifiedAccess>]
module Foo9682 =
    let foo: Foo9682 = Foo9682.Foo Foo9681.foo

    let tryGetFoo (foo: Foo9682) : Foo9681 option =
        match foo with
        | Foo9682.Foo foo -> Some foo
        | Foo9682.Bar -> None
