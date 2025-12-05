namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3358 =
    | Foo of Foo3357
    | Bar

[<RequireQualifiedAccess>]
module Foo3358 =
    let foo: Foo3358 = Foo3358.Foo Foo3357.foo

    let tryGetFoo (foo: Foo3358) : Foo3357 option =
        match foo with
        | Foo3358.Foo foo -> Some foo
        | Foo3358.Bar -> None
