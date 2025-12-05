namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6422 =
    | Foo of Foo6421
    | Bar

[<RequireQualifiedAccess>]
module Foo6422 =
    let foo: Foo6422 = Foo6422.Foo Foo6421.foo

    let tryGetFoo (foo: Foo6422) : Foo6421 option =
        match foo with
        | Foo6422.Foo foo -> Some foo
        | Foo6422.Bar -> None
