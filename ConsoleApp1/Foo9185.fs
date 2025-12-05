namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9185 =
    | Foo of Foo9184
    | Bar

[<RequireQualifiedAccess>]
module Foo9185 =
    let foo: Foo9185 = Foo9185.Foo Foo9184.foo

    let tryGetFoo (foo: Foo9185) : Foo9184 option =
        match foo with
        | Foo9185.Foo foo -> Some foo
        | Foo9185.Bar -> None
