namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3227 =
    | Foo of Foo3226
    | Bar

[<RequireQualifiedAccess>]
module Foo3227 =
    let foo: Foo3227 = Foo3227.Foo Foo3226.foo

    let tryGetFoo (foo: Foo3227) : Foo3226 option =
        match foo with
        | Foo3227.Foo foo -> Some foo
        | Foo3227.Bar -> None
