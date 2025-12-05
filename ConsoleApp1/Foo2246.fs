namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2246 =
    | Foo of Foo2245
    | Bar

[<RequireQualifiedAccess>]
module Foo2246 =
    let foo: Foo2246 = Foo2246.Foo Foo2245.foo

    let tryGetFoo (foo: Foo2246) : Foo2245 option =
        match foo with
        | Foo2246.Foo foo -> Some foo
        | Foo2246.Bar -> None
