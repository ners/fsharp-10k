namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9150 =
    | Foo of Foo9149
    | Bar

[<RequireQualifiedAccess>]
module Foo9150 =
    let foo: Foo9150 = Foo9150.Foo Foo9149.foo

    let tryGetFoo (foo: Foo9150) : Foo9149 option =
        match foo with
        | Foo9150.Foo foo -> Some foo
        | Foo9150.Bar -> None
