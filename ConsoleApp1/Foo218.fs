namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo218 =
    | Foo of Foo217
    | Bar

[<RequireQualifiedAccess>]
module Foo218 =
    let foo: Foo218 = Foo218.Foo Foo217.foo

    let tryGetFoo (foo: Foo218) : Foo217 option =
        match foo with
        | Foo218.Foo foo -> Some foo
        | Foo218.Bar -> None
