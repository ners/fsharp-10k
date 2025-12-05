namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9246 =
    | Foo of Foo9245
    | Bar

[<RequireQualifiedAccess>]
module Foo9246 =
    let foo: Foo9246 = Foo9246.Foo Foo9245.foo

    let tryGetFoo (foo: Foo9246) : Foo9245 option =
        match foo with
        | Foo9246.Foo foo -> Some foo
        | Foo9246.Bar -> None
