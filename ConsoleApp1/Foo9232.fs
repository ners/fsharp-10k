namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9232 =
    | Foo of Foo9231
    | Bar

[<RequireQualifiedAccess>]
module Foo9232 =
    let foo: Foo9232 = Foo9232.Foo Foo9231.foo

    let tryGetFoo (foo: Foo9232) : Foo9231 option =
        match foo with
        | Foo9232.Foo foo -> Some foo
        | Foo9232.Bar -> None
