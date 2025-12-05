namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2289 =
    | Foo of Foo2288
    | Bar

[<RequireQualifiedAccess>]
module Foo2289 =
    let foo: Foo2289 = Foo2289.Foo Foo2288.foo

    let tryGetFoo (foo: Foo2289) : Foo2288 option =
        match foo with
        | Foo2289.Foo foo -> Some foo
        | Foo2289.Bar -> None
