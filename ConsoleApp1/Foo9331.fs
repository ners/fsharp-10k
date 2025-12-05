namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9331 =
    | Foo of Foo9330
    | Bar

[<RequireQualifiedAccess>]
module Foo9331 =
    let foo: Foo9331 = Foo9331.Foo Foo9330.foo

    let tryGetFoo (foo: Foo9331) : Foo9330 option =
        match foo with
        | Foo9331.Foo foo -> Some foo
        | Foo9331.Bar -> None
