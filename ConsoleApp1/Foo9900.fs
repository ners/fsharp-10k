namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9900 =
    | Foo of Foo9899
    | Bar

[<RequireQualifiedAccess>]
module Foo9900 =
    let foo: Foo9900 = Foo9900.Foo Foo9899.foo

    let tryGetFoo (foo: Foo9900) : Foo9899 option =
        match foo with
        | Foo9900.Foo foo -> Some foo
        | Foo9900.Bar -> None
