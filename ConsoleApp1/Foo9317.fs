namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9317 =
    | Foo of Foo9316
    | Bar

[<RequireQualifiedAccess>]
module Foo9317 =
    let foo: Foo9317 = Foo9317.Foo Foo9316.foo

    let tryGetFoo (foo: Foo9317) : Foo9316 option =
        match foo with
        | Foo9317.Foo foo -> Some foo
        | Foo9317.Bar -> None
