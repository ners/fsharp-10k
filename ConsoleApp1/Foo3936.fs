namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3936 =
    | Foo of Foo3935
    | Bar

[<RequireQualifiedAccess>]
module Foo3936 =
    let foo: Foo3936 = Foo3936.Foo Foo3935.foo

    let tryGetFoo (foo: Foo3936) : Foo3935 option =
        match foo with
        | Foo3936.Foo foo -> Some foo
        | Foo3936.Bar -> None
