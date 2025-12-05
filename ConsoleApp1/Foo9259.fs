namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9259 =
    | Foo of Foo9258
    | Bar

[<RequireQualifiedAccess>]
module Foo9259 =
    let foo: Foo9259 = Foo9259.Foo Foo9258.foo

    let tryGetFoo (foo: Foo9259) : Foo9258 option =
        match foo with
        | Foo9259.Foo foo -> Some foo
        | Foo9259.Bar -> None
