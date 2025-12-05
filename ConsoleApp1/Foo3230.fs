namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3230 =
    | Foo of Foo3229
    | Bar

[<RequireQualifiedAccess>]
module Foo3230 =
    let foo: Foo3230 = Foo3230.Foo Foo3229.foo

    let tryGetFoo (foo: Foo3230) : Foo3229 option =
        match foo with
        | Foo3230.Foo foo -> Some foo
        | Foo3230.Bar -> None
