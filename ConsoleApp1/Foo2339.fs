namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2339 =
    | Foo of Foo2338
    | Bar

[<RequireQualifiedAccess>]
module Foo2339 =
    let foo: Foo2339 = Foo2339.Foo Foo2338.foo

    let tryGetFoo (foo: Foo2339) : Foo2338 option =
        match foo with
        | Foo2339.Foo foo -> Some foo
        | Foo2339.Bar -> None
