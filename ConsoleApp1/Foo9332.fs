namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9332 =
    | Foo of Foo9331
    | Bar

[<RequireQualifiedAccess>]
module Foo9332 =
    let foo: Foo9332 = Foo9332.Foo Foo9331.foo

    let tryGetFoo (foo: Foo9332) : Foo9331 option =
        match foo with
        | Foo9332.Foo foo -> Some foo
        | Foo9332.Bar -> None
