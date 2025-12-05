namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2287 =
    | Foo of Foo2286
    | Bar

[<RequireQualifiedAccess>]
module Foo2287 =
    let foo: Foo2287 = Foo2287.Foo Foo2286.foo

    let tryGetFoo (foo: Foo2287) : Foo2286 option =
        match foo with
        | Foo2287.Foo foo -> Some foo
        | Foo2287.Bar -> None
