namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3937 =
    | Foo of Foo3936
    | Bar

[<RequireQualifiedAccess>]
module Foo3937 =
    let foo: Foo3937 = Foo3937.Foo Foo3936.foo

    let tryGetFoo (foo: Foo3937) : Foo3936 option =
        match foo with
        | Foo3937.Foo foo -> Some foo
        | Foo3937.Bar -> None
