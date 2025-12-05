namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2541 =
    | Foo of Foo2540
    | Bar

[<RequireQualifiedAccess>]
module Foo2541 =
    let foo: Foo2541 = Foo2541.Foo Foo2540.foo

    let tryGetFoo (foo: Foo2541) : Foo2540 option =
        match foo with
        | Foo2541.Foo foo -> Some foo
        | Foo2541.Bar -> None
