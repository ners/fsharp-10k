namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3220 =
    | Foo of Foo3219
    | Bar

[<RequireQualifiedAccess>]
module Foo3220 =
    let foo: Foo3220 = Foo3220.Foo Foo3219.foo

    let tryGetFoo (foo: Foo3220) : Foo3219 option =
        match foo with
        | Foo3220.Foo foo -> Some foo
        | Foo3220.Bar -> None
