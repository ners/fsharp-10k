namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3824 =
    | Foo of Foo3823
    | Bar

[<RequireQualifiedAccess>]
module Foo3824 =
    let foo: Foo3824 = Foo3824.Foo Foo3823.foo

    let tryGetFoo (foo: Foo3824) : Foo3823 option =
        match foo with
        | Foo3824.Foo foo -> Some foo
        | Foo3824.Bar -> None
