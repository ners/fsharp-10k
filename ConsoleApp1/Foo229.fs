namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo229 =
    | Foo of Foo228
    | Bar

[<RequireQualifiedAccess>]
module Foo229 =
    let foo: Foo229 = Foo229.Foo Foo228.foo

    let tryGetFoo (foo: Foo229) : Foo228 option =
        match foo with
        | Foo229.Foo foo -> Some foo
        | Foo229.Bar -> None
