namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6366 =
    | Foo of Foo6365
    | Bar

[<RequireQualifiedAccess>]
module Foo6366 =
    let foo: Foo6366 = Foo6366.Foo Foo6365.foo

    let tryGetFoo (foo: Foo6366) : Foo6365 option =
        match foo with
        | Foo6366.Foo foo -> Some foo
        | Foo6366.Bar -> None
