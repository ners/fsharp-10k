namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo459 =
    | Foo of Foo458
    | Bar

[<RequireQualifiedAccess>]
module Foo459 =
    let foo: Foo459 = Foo459.Foo Foo458.foo

    let tryGetFoo (foo: Foo459) : Foo458 option =
        match foo with
        | Foo459.Foo foo -> Some foo
        | Foo459.Bar -> None
