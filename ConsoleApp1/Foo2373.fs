namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2373 =
    | Foo of Foo2372
    | Bar

[<RequireQualifiedAccess>]
module Foo2373 =
    let foo: Foo2373 = Foo2373.Foo Foo2372.foo

    let tryGetFoo (foo: Foo2373) : Foo2372 option =
        match foo with
        | Foo2373.Foo foo -> Some foo
        | Foo2373.Bar -> None
