namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9084 =
    | Foo of Foo9083
    | Bar

[<RequireQualifiedAccess>]
module Foo9084 =
    let foo: Foo9084 = Foo9084.Foo Foo9083.foo

    let tryGetFoo (foo: Foo9084) : Foo9083 option =
        match foo with
        | Foo9084.Foo foo -> Some foo
        | Foo9084.Bar -> None
