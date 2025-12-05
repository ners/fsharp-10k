namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9309 =
    | Foo of Foo9308
    | Bar

[<RequireQualifiedAccess>]
module Foo9309 =
    let foo: Foo9309 = Foo9309.Foo Foo9308.foo

    let tryGetFoo (foo: Foo9309) : Foo9308 option =
        match foo with
        | Foo9309.Foo foo -> Some foo
        | Foo9309.Bar -> None
