namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9804 =
    | Foo of Foo9803
    | Bar

[<RequireQualifiedAccess>]
module Foo9804 =
    let foo: Foo9804 = Foo9804.Foo Foo9803.foo

    let tryGetFoo (foo: Foo9804) : Foo9803 option =
        match foo with
        | Foo9804.Foo foo -> Some foo
        | Foo9804.Bar -> None
