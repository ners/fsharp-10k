namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2300 =
    | Foo of Foo2299
    | Bar

[<RequireQualifiedAccess>]
module Foo2300 =
    let foo: Foo2300 = Foo2300.Foo Foo2299.foo

    let tryGetFoo (foo: Foo2300) : Foo2299 option =
        match foo with
        | Foo2300.Foo foo -> Some foo
        | Foo2300.Bar -> None
