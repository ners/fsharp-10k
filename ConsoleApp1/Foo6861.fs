namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6861 =
    | Foo of Foo6860
    | Bar

[<RequireQualifiedAccess>]
module Foo6861 =
    let foo: Foo6861 = Foo6861.Foo Foo6860.foo

    let tryGetFoo (foo: Foo6861) : Foo6860 option =
        match foo with
        | Foo6861.Foo foo -> Some foo
        | Foo6861.Bar -> None
