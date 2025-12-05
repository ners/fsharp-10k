namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9892 =
    | Foo of Foo9891
    | Bar

[<RequireQualifiedAccess>]
module Foo9892 =
    let foo: Foo9892 = Foo9892.Foo Foo9891.foo

    let tryGetFoo (foo: Foo9892) : Foo9891 option =
        match foo with
        | Foo9892.Foo foo -> Some foo
        | Foo9892.Bar -> None
