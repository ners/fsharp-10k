namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2386 =
    | Foo of Foo2385
    | Bar

[<RequireQualifiedAccess>]
module Foo2386 =
    let foo: Foo2386 = Foo2386.Foo Foo2385.foo

    let tryGetFoo (foo: Foo2386) : Foo2385 option =
        match foo with
        | Foo2386.Foo foo -> Some foo
        | Foo2386.Bar -> None
