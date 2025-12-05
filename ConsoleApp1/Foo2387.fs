namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2387 =
    | Foo of Foo2386
    | Bar

[<RequireQualifiedAccess>]
module Foo2387 =
    let foo: Foo2387 = Foo2387.Foo Foo2386.foo

    let tryGetFoo (foo: Foo2387) : Foo2386 option =
        match foo with
        | Foo2387.Foo foo -> Some foo
        | Foo2387.Bar -> None
