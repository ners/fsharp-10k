namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9798 =
    | Foo of Foo9797
    | Bar

[<RequireQualifiedAccess>]
module Foo9798 =
    let foo: Foo9798 = Foo9798.Foo Foo9797.foo

    let tryGetFoo (foo: Foo9798) : Foo9797 option =
        match foo with
        | Foo9798.Foo foo -> Some foo
        | Foo9798.Bar -> None
