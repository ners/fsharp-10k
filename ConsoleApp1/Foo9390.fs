namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9390 =
    | Foo of Foo9389
    | Bar

[<RequireQualifiedAccess>]
module Foo9390 =
    let foo: Foo9390 = Foo9390.Foo Foo9389.foo

    let tryGetFoo (foo: Foo9390) : Foo9389 option =
        match foo with
        | Foo9390.Foo foo -> Some foo
        | Foo9390.Bar -> None
