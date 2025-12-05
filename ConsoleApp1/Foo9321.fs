namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9321 =
    | Foo of Foo9320
    | Bar

[<RequireQualifiedAccess>]
module Foo9321 =
    let foo: Foo9321 = Foo9321.Foo Foo9320.foo

    let tryGetFoo (foo: Foo9321) : Foo9320 option =
        match foo with
        | Foo9321.Foo foo -> Some foo
        | Foo9321.Bar -> None
