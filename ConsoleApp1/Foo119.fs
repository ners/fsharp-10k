namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo119 =
    | Foo of Foo118
    | Bar

[<RequireQualifiedAccess>]
module Foo119 =
    let foo: Foo119 = Foo119.Foo Foo118.foo

    let tryGetFoo (foo: Foo119) : Foo118 option =
        match foo with
        | Foo119.Foo foo -> Some foo
        | Foo119.Bar -> None
