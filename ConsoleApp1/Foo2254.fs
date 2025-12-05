namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2254 =
    | Foo of Foo2253
    | Bar

[<RequireQualifiedAccess>]
module Foo2254 =
    let foo: Foo2254 = Foo2254.Foo Foo2253.foo

    let tryGetFoo (foo: Foo2254) : Foo2253 option =
        match foo with
        | Foo2254.Foo foo -> Some foo
        | Foo2254.Bar -> None
