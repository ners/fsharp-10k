namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9153 =
    | Foo of Foo9152
    | Bar

[<RequireQualifiedAccess>]
module Foo9153 =
    let foo: Foo9153 = Foo9153.Foo Foo9152.foo

    let tryGetFoo (foo: Foo9153) : Foo9152 option =
        match foo with
        | Foo9153.Foo foo -> Some foo
        | Foo9153.Bar -> None
