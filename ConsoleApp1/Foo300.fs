namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo300 =
    | Foo of Foo299
    | Bar

[<RequireQualifiedAccess>]
module Foo300 =
    let foo: Foo300 = Foo300.Foo Foo299.foo

    let tryGetFoo (foo: Foo300) : Foo299 option =
        match foo with
        | Foo300.Foo foo -> Some foo
        | Foo300.Bar -> None
