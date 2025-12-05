namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1440 =
    | Foo of Foo1439
    | Bar

[<RequireQualifiedAccess>]
module Foo1440 =
    let foo: Foo1440 = Foo1440.Foo Foo1439.foo

    let tryGetFoo (foo: Foo1440) : Foo1439 option =
        match foo with
        | Foo1440.Foo foo -> Some foo
        | Foo1440.Bar -> None
