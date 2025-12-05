namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo634 =
    | Foo of Foo633
    | Bar

[<RequireQualifiedAccess>]
module Foo634 =
    let foo: Foo634 = Foo634.Foo Foo633.foo

    let tryGetFoo (foo: Foo634) : Foo633 option =
        match foo with
        | Foo634.Foo foo -> Some foo
        | Foo634.Bar -> None
