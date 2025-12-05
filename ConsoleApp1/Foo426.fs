namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo426 =
    | Foo of Foo425
    | Bar

[<RequireQualifiedAccess>]
module Foo426 =
    let foo: Foo426 = Foo426.Foo Foo425.foo

    let tryGetFoo (foo: Foo426) : Foo425 option =
        match foo with
        | Foo426.Foo foo -> Some foo
        | Foo426.Bar -> None
