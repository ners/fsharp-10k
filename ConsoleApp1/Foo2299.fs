namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2299 =
    | Foo of Foo2298
    | Bar

[<RequireQualifiedAccess>]
module Foo2299 =
    let foo: Foo2299 = Foo2299.Foo Foo2298.foo

    let tryGetFoo (foo: Foo2299) : Foo2298 option =
        match foo with
        | Foo2299.Foo foo -> Some foo
        | Foo2299.Bar -> None
