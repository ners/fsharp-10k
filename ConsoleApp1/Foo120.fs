namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo120 =
    | Foo of Foo119
    | Bar

[<RequireQualifiedAccess>]
module Foo120 =
    let foo: Foo120 = Foo120.Foo Foo119.foo

    let tryGetFoo (foo: Foo120) : Foo119 option =
        match foo with
        | Foo120.Foo foo -> Some foo
        | Foo120.Bar -> None
