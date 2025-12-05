namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9399 =
    | Foo of Foo9398
    | Bar

[<RequireQualifiedAccess>]
module Foo9399 =
    let foo: Foo9399 = Foo9399.Foo Foo9398.foo

    let tryGetFoo (foo: Foo9399) : Foo9398 option =
        match foo with
        | Foo9399.Foo foo -> Some foo
        | Foo9399.Bar -> None
