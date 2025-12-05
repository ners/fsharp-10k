namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5240 =
    | Foo of Foo5239
    | Bar

[<RequireQualifiedAccess>]
module Foo5240 =
    let foo: Foo5240 = Foo5240.Foo Foo5239.foo

    let tryGetFoo (foo: Foo5240) : Foo5239 option =
        match foo with
        | Foo5240.Foo foo -> Some foo
        | Foo5240.Bar -> None
