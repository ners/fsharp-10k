namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9777 =
    | Foo of Foo9776
    | Bar

[<RequireQualifiedAccess>]
module Foo9777 =
    let foo: Foo9777 = Foo9777.Foo Foo9776.foo

    let tryGetFoo (foo: Foo9777) : Foo9776 option =
        match foo with
        | Foo9777.Foo foo -> Some foo
        | Foo9777.Bar -> None
