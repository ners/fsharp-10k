namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo299 =
    | Foo of Foo298
    | Bar

[<RequireQualifiedAccess>]
module Foo299 =
    let foo: Foo299 = Foo299.Foo Foo298.foo

    let tryGetFoo (foo: Foo299) : Foo298 option =
        match foo with
        | Foo299.Foo foo -> Some foo
        | Foo299.Bar -> None
