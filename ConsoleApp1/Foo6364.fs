namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6364 =
    | Foo of Foo6363
    | Bar

[<RequireQualifiedAccess>]
module Foo6364 =
    let foo: Foo6364 = Foo6364.Foo Foo6363.foo

    let tryGetFoo (foo: Foo6364) : Foo6363 option =
        match foo with
        | Foo6364.Foo foo -> Some foo
        | Foo6364.Bar -> None
