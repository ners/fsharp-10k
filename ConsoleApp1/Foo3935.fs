namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3935 =
    | Foo of Foo3934
    | Bar

[<RequireQualifiedAccess>]
module Foo3935 =
    let foo: Foo3935 = Foo3935.Foo Foo3934.foo

    let tryGetFoo (foo: Foo3935) : Foo3934 option =
        match foo with
        | Foo3935.Foo foo -> Some foo
        | Foo3935.Bar -> None
