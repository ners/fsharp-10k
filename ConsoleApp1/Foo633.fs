namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo633 =
    | Foo of Foo632
    | Bar

[<RequireQualifiedAccess>]
module Foo633 =
    let foo: Foo633 = Foo633.Foo Foo632.foo

    let tryGetFoo (foo: Foo633) : Foo632 option =
        match foo with
        | Foo633.Foo foo -> Some foo
        | Foo633.Bar -> None
