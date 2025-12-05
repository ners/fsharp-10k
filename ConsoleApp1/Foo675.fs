namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo675 =
    | Foo of Foo674
    | Bar

[<RequireQualifiedAccess>]
module Foo675 =
    let foo: Foo675 = Foo675.Foo Foo674.foo

    let tryGetFoo (foo: Foo675) : Foo674 option =
        match foo with
        | Foo675.Foo foo -> Some foo
        | Foo675.Bar -> None
