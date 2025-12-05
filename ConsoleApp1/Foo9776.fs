namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9776 =
    | Foo of Foo9775
    | Bar

[<RequireQualifiedAccess>]
module Foo9776 =
    let foo: Foo9776 = Foo9776.Foo Foo9775.foo

    let tryGetFoo (foo: Foo9776) : Foo9775 option =
        match foo with
        | Foo9776.Foo foo -> Some foo
        | Foo9776.Bar -> None
