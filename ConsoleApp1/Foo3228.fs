namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3228 =
    | Foo of Foo3227
    | Bar

[<RequireQualifiedAccess>]
module Foo3228 =
    let foo: Foo3228 = Foo3228.Foo Foo3227.foo

    let tryGetFoo (foo: Foo3228) : Foo3227 option =
        match foo with
        | Foo3228.Foo foo -> Some foo
        | Foo3228.Bar -> None
