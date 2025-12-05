namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3810 =
    | Foo of Foo3809
    | Bar

[<RequireQualifiedAccess>]
module Foo3810 =
    let foo: Foo3810 = Foo3810.Foo Foo3809.foo

    let tryGetFoo (foo: Foo3810) : Foo3809 option =
        match foo with
        | Foo3810.Foo foo -> Some foo
        | Foo3810.Bar -> None
