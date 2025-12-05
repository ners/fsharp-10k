namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6316 =
    | Foo of Foo6315
    | Bar

[<RequireQualifiedAccess>]
module Foo6316 =
    let foo: Foo6316 = Foo6316.Foo Foo6315.foo

    let tryGetFoo (foo: Foo6316) : Foo6315 option =
        match foo with
        | Foo6316.Foo foo -> Some foo
        | Foo6316.Bar -> None
