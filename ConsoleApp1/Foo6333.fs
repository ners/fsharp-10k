namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6333 =
    | Foo of Foo6332
    | Bar

[<RequireQualifiedAccess>]
module Foo6333 =
    let foo: Foo6333 = Foo6333.Foo Foo6332.foo

    let tryGetFoo (foo: Foo6333) : Foo6332 option =
        match foo with
        | Foo6333.Foo foo -> Some foo
        | Foo6333.Bar -> None
