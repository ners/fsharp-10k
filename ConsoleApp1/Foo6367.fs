namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6367 =
    | Foo of Foo6366
    | Bar

[<RequireQualifiedAccess>]
module Foo6367 =
    let foo: Foo6367 = Foo6367.Foo Foo6366.foo

    let tryGetFoo (foo: Foo6367) : Foo6366 option =
        match foo with
        | Foo6367.Foo foo -> Some foo
        | Foo6367.Bar -> None
