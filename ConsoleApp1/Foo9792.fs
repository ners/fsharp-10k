namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9792 =
    | Foo of Foo9791
    | Bar

[<RequireQualifiedAccess>]
module Foo9792 =
    let foo: Foo9792 = Foo9792.Foo Foo9791.foo

    let tryGetFoo (foo: Foo9792) : Foo9791 option =
        match foo with
        | Foo9792.Foo foo -> Some foo
        | Foo9792.Bar -> None
