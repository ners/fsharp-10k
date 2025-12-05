namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9799 =
    | Foo of Foo9798
    | Bar

[<RequireQualifiedAccess>]
module Foo9799 =
    let foo: Foo9799 = Foo9799.Foo Foo9798.foo

    let tryGetFoo (foo: Foo9799) : Foo9798 option =
        match foo with
        | Foo9799.Foo foo -> Some foo
        | Foo9799.Bar -> None
