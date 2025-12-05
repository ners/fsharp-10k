namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9992 =
    | Foo of Foo9991
    | Bar

[<RequireQualifiedAccess>]
module Foo9992 =
    let foo: Foo9992 = Foo9992.Foo Foo9991.foo

    let tryGetFoo (foo: Foo9992) : Foo9991 option =
        match foo with
        | Foo9992.Foo foo -> Some foo
        | Foo9992.Bar -> None
