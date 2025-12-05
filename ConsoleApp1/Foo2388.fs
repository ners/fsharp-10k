namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2388 =
    | Foo of Foo2387
    | Bar

[<RequireQualifiedAccess>]
module Foo2388 =
    let foo: Foo2388 = Foo2388.Foo Foo2387.foo

    let tryGetFoo (foo: Foo2388) : Foo2387 option =
        match foo with
        | Foo2388.Foo foo -> Some foo
        | Foo2388.Bar -> None
