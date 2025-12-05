namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9620 =
    | Foo of Foo9619
    | Bar

[<RequireQualifiedAccess>]
module Foo9620 =
    let foo: Foo9620 = Foo9620.Foo Foo9619.foo

    let tryGetFoo (foo: Foo9620) : Foo9619 option =
        match foo with
        | Foo9620.Foo foo -> Some foo
        | Foo9620.Bar -> None
