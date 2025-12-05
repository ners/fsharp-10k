namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9997 =
    | Foo of Foo9996
    | Bar

[<RequireQualifiedAccess>]
module Foo9997 =
    let foo: Foo9997 = Foo9997.Foo Foo9996.foo

    let tryGetFoo (foo: Foo9997) : Foo9996 option =
        match foo with
        | Foo9997.Foo foo -> Some foo
        | Foo9997.Bar -> None
