namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9400 =
    | Foo of Foo9399
    | Bar

[<RequireQualifiedAccess>]
module Foo9400 =
    let foo: Foo9400 = Foo9400.Foo Foo9399.foo

    let tryGetFoo (foo: Foo9400) : Foo9399 option =
        match foo with
        | Foo9400.Foo foo -> Some foo
        | Foo9400.Bar -> None
